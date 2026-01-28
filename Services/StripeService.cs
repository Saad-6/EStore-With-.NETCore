using EStore.Entities;
using EStore.Interfaces;
using EStore.Models;
using EStore.Models.Order;
using Stripe;
using LinqToDB;

namespace EStore.Services;

public class StripePaymentGateway : IPaymentGateway
{
    private readonly IPaymentGatewayHandler _paymentGatewayHandler;
    private readonly IAltDataContext _altDataContext;
    private readonly IAppSettingsService _appSettingsService;
    private readonly IPaymentTransactionService _paymentTransactionService;
    private readonly ILogRepository _logger;

    public StripePaymentGateway(
        IPaymentGatewayHandler paymentGatewayHandler,
        IAltDataContext altDataContext,
        IAppSettingsService appSettingsService,
        IPaymentTransactionService paymentTransactionService,
        ILogRepository logger)
    {
        _paymentGatewayHandler = paymentGatewayHandler;
        _altDataContext = altDataContext;
        _appSettingsService = appSettingsService;
        _paymentTransactionService = paymentTransactionService;
        _logger = logger;
    }

    private async Task<PaymentGatewayEntity> GetActiveGatewayAsync()
    {
        var gateway = await _paymentGatewayHandler.GetActiveEPaymentMethodAsync();
        if (gateway == null)
        {
            throw new InvalidOperationException("No active Stripe payment gateway configured.");
        }
        // Assuming PaymentGatewayEntity has properties like SecretKey, PublishableKey, WebhookSecret, Provider
        if (gateway.Name.ToLower() != "stripe")
        {
            throw new InvalidOperationException("Gateway is not configured for Stripe.");
        }
        return gateway;
    }

    public async Task<Response> CreatePaymentAsync(OrderCreateDto orderDto)
    {
        try
        {
            var gateway = await GetActiveGatewayAsync();
            StripeConfiguration.ApiKey = gateway.SecretKey;
            var currencySettings = await _appSettingsService.GetCurrencySettingsAsync();

            var amount = (long)(orderDto.Total * 100); // Convert to cents
            var currency = currencySettings.Code.ToLower();

            var options = new PaymentIntentCreateOptions
            {
                Amount = amount,
                Currency = currency,
                AutomaticPaymentMethods = new PaymentIntentAutomaticPaymentMethodsOptions
                {
                    Enabled = true,
                },
                Metadata = new Dictionary<string, string>
                {
                    { "OrderId", orderDto.OrderId ?? string.Empty },
                    { "UserId", orderDto.UserId ?? "Guest" },
                    { "OrderTotal", orderDto.Total.ToString() },
                    // Add more if needed, e.g., serialized cart items for webhook processing
                },
                // Optionally add billing details if available
                // But typically collected on client-side with Elements
            };

            if (orderDto.Address != null)
            {
                options.ReceiptEmail = null; // Add if email available
                // Billing details are usually set during confirmation on client
            }

            var service = new PaymentIntentService();
            var paymentIntent = await service.CreateAsync(options);

            // Save payment transaction for tracking and idempotency
            var idempotencyKey = $"{orderDto.OrderId}_{DateTime.UtcNow.Ticks}";
            await _paymentTransactionService.CreateTransactionAsync(
                orderId: orderDto.OrderId ?? string.Empty,
                paymentIntentId: paymentIntent.Id,
                paymentMethod: "stripe",
                amount: orderDto.Total,
                currency: currency,
                clientSecret: paymentIntent.ClientSecret,
                idempotencyKey: idempotencyKey
            );

            return new Response
            {
                Success = true,
                Data = new {
                    ClientSecret = paymentIntent.ClientSecret,
                    OrderId = orderDto.OrderId
                }
            };
        }
        catch (StripeException ex)
        {
            await _logger.LogAsync($"Stripe error creating payment: {ex.StripeError.Message}");
            return new Response { Success = false, Error = $"Stripe error: {ex.StripeError.Message}" };
        }
        catch (Exception ex)
        {
            await _logger.LogAsync($"Error creating payment: {ex}");
            return new Response { Success = false, Error = $"Unexpected error: {ex.Message}" };
        }
    }

    public async Task<bool> VerifyPaymentAsync(string paymentId)
    {
        try
        {
            var gateway = await GetActiveGatewayAsync();
            StripeConfiguration.ApiKey = gateway.SecretKey;

            var service = new PaymentIntentService();
            var paymentIntent = await service.GetAsync(paymentId);
            var paymentStatus = paymentIntent.Status;
            return paymentStatus == "succeeded";
        }
        catch (Exception ex)
        {
            await _logger.LogAsync($"Error verifying payment: {ex.Message} {ex.ToString()}");
            return false;
        }
    }

    public async Task<bool> HandleWebhookAsync(HttpRequest request)
    {
        try
        {
            var gateway = await GetActiveGatewayAsync();
            StripeConfiguration.ApiKey = gateway.SecretKey;
            var webhookSecret = gateway.WebhookSecret; // WebhookSecret property

            await _logger.LogAsync($"Webhook received - Secret configured: {!string.IsNullOrEmpty(webhookSecret)}");

            // Ensure we're at the beginning of the stream
            if (request.Body.CanSeek)
            {
                request.Body.Position = 0;
            }

            // Read the request body as a string
            string json;
            using (var reader = new StreamReader(request.Body, System.Text.Encoding.UTF8, leaveOpen: true))
            {
                json = await reader.ReadToEndAsync();
            }

            // Reset for potential re-reads
            if (request.Body.CanSeek)
            {
                request.Body.Position = 0;
            }

            await _logger.LogAsync($"Webhook body length: {json?.Length ?? 0}");

            if (string.IsNullOrEmpty(json))
            {
                await _logger.LogAsync("Webhook body is empty");
                return false;
            }

            Event stripeEvent;

            try
            {
                var signature = request.Headers["Stripe-Signature"].ToString();
                await _logger.LogAsync($"Stripe signature present: {!string.IsNullOrEmpty(signature)}");

                if (string.IsNullOrEmpty(signature))
                {
                    await _logger.LogAsync("Stripe-Signature header is missing");
                    return false;
                }

                stripeEvent = EventUtility.ConstructEvent(
                    json,
                    signature,
                    webhookSecret,
                    throwOnApiVersionMismatch: false
                );

                await _logger.LogAsync($"Webhook event verified successfully: {stripeEvent.Type}");
            }
            catch (StripeException ex)
            {
                await _logger.LogAsync($"Webhook signature verification failed: {ex.Message}");
                return false; // Invalid signature
            }

            // Handle the event
            switch (stripeEvent.Type)
            {
                case "payment_intent.succeeded":
                    var paymentIntent = stripeEvent.Data.Object as PaymentIntent;
                    if (paymentIntent != null)
                    {
                        await HandlePaymentSucceededAsync(paymentIntent);
                    }
                    break;

                case "payment_intent.payment_failed":
                    var failedPaymentIntent = stripeEvent.Data.Object as PaymentIntent;
                    if (failedPaymentIntent != null)
                    {
                        await HandlePaymentFailedAsync(failedPaymentIntent);
                    }
                    break;

                case "payment_intent.canceled":
                    var canceledPaymentIntent = stripeEvent.Data.Object as PaymentIntent;
                    if (canceledPaymentIntent != null)
                    {
                        await HandlePaymentCanceledAsync(canceledPaymentIntent);
                    }
                    break;

                case "charge.refunded":
                    var charge = stripeEvent.Data.Object as Charge;
                    if (charge != null)
                    {
                        await HandleChargeRefundedAsync(charge);
                    }
                    break;

                default:
                    await _logger.LogAsync($"Unhandled webhook event type: {stripeEvent.Type}");
                    break;
            }

            return true;
        }
        catch (Exception ex)
        {
            await _logger.LogAsync($"Error handling webhook: {ex}");
            return false;
        }
    }

    private async Task HandlePaymentSucceededAsync(PaymentIntent paymentIntent)
    {
        try
        {
            // Check for idempotency - prevent duplicate processing
            var alreadyProcessed = await _paymentTransactionService.IsPaymentAlreadyProcessedAsync(paymentIntent.Id);
            if (alreadyProcessed)
            {
                await _logger.LogAsync($"Payment {paymentIntent.Id} already processed, skipping");
                return;
            }

            // Update payment transaction status
            await _paymentTransactionService.UpdateTransactionStatusAsync(paymentIntent.Id, "succeeded");

            // Get order ID from metadata
            if (paymentIntent.Metadata.TryGetValue("OrderId", out var orderId) && !string.IsNullOrEmpty(orderId))
            {
                // Update order status and mark payment as processed
                var order = await _altDataContext.Orders.FirstOrDefaultAsync(o => o.Id == orderId);
                if (order != null)
                {
                    order.PaymentProcessed = true;
                    order.Status = "confirmed";
                    await _altDataContext.UpdateAsync(order);
                    await _logger.LogAsync($"Order {orderId} payment confirmed");
                }
                else
                {
                    await _logger.LogAsync($"Order {orderId} not found for payment {paymentIntent.Id}");
                }
            }
            else
            {
                await _logger.LogAsync($"No OrderId in metadata for payment {paymentIntent.Id}");
            }
        }
        catch (Exception ex)
        {
            await _logger.LogAsync($"Error handling payment succeeded: {ex}");
        }
    }

    private async Task HandlePaymentFailedAsync(PaymentIntent paymentIntent)
    {
        try
        {
            var failureReason = paymentIntent.LastPaymentError?.Message ?? "Unknown error";

            // Update payment transaction status
            await _paymentTransactionService.UpdateTransactionStatusAsync(
                paymentIntent.Id,
                "failed",
                failureReason);

            // Get order ID from metadata
            if (paymentIntent.Metadata.TryGetValue("OrderId", out var orderId) && !string.IsNullOrEmpty(orderId))
            {
                // Update order status
                var order = await _altDataContext.Orders.FirstOrDefaultAsync(o => o.Id == orderId);
                if (order != null)
                {
                    order.Status = "cancelled";
                    await _altDataContext.UpdateAsync(order);
                    await _logger.LogAsync($"Order {orderId} cancelled due to payment failure: {failureReason}");
                }
            }
        }
        catch (Exception ex)
        {
            await _logger.LogAsync($"Error handling payment failed: {ex}");
        }
    }

    private async Task HandlePaymentCanceledAsync(PaymentIntent paymentIntent)
    {
        try
        {
            // Update payment transaction status
            await _paymentTransactionService.UpdateTransactionStatusAsync(
                paymentIntent.Id,
                "canceled",
                "Payment was canceled");

            // Get order ID from metadata
            if (paymentIntent.Metadata.TryGetValue("OrderId", out var orderId) && !string.IsNullOrEmpty(orderId))
            {
                // Update order status
                var order = await _altDataContext.Orders.FirstOrDefaultAsync(o => o.Id == orderId);
                if (order != null)
                {
                    order.Status = "cancelled";
                    await _altDataContext.UpdateAsync(order);
                    await _logger.LogAsync($"Order {orderId} marked as cancelled");
                }
            }
        }
        catch (Exception ex)
        {
            await _logger.LogAsync($"Error handling payment canceled: {ex}");
        }
    }

    private async Task HandleChargeRefundedAsync(Charge charge)
    {
        try
        {
            // Get payment intent ID from charge
            var paymentIntentId = charge.PaymentIntentId;
            if (string.IsNullOrEmpty(paymentIntentId))
            {
                await _logger.LogAsync("No PaymentIntentId found in refunded charge");
                return;
            }

            // Update payment transaction status
            await _paymentTransactionService.UpdateTransactionStatusAsync(
                paymentIntentId,
                "refunded",
                $"Refund amount: {charge.AmountRefunded / 100m}");

            // Get transaction to find order ID
            var transaction = await _paymentTransactionService.GetTransactionByPaymentIntentIdAsync(paymentIntentId);
            if (transaction != null && !string.IsNullOrEmpty(transaction.OrderId))
            {
                var order = await _altDataContext.Orders.FirstOrDefaultAsync(o => o.Id == transaction.OrderId);
                if (order != null)
                {
                    order.Status = "cancelled";
                    order.PaymentProcessed = false;
                    await _altDataContext.UpdateAsync(order);
                    await _logger.LogAsync($"Order {transaction.OrderId} cancelled due to refund");
                }
            }
        }
        catch (Exception ex)
        {
            await _logger.LogAsync($"Error handling charge refunded: {ex}");
        }
    }

    public async Task<Response> RefundAsync(string paymentId)
    {
        try
        {
            var gateway = await GetActiveGatewayAsync();
            StripeConfiguration.ApiKey = gateway.SecretKey;

            var options = new RefundCreateOptions
            {
                PaymentIntent = paymentId,
                // Amount = optional partial refund
            };

            var service = new RefundService();
            var refund = await service.CreateAsync(options);

            if (refund.Status == "succeeded")
            {
                // Update payment transaction status
                await _paymentTransactionService.UpdateTransactionStatusAsync(
                    paymentId,
                    "refunded",
                    $"Refund amount: {refund.Amount / 100m}");

                // Update order status
                var transaction = await _paymentTransactionService.GetTransactionByPaymentIntentIdAsync(paymentId);
                if (transaction != null && !string.IsNullOrEmpty(transaction.OrderId))
                {
                    var order = await _altDataContext.Orders.FirstOrDefaultAsync(o => o.Id == transaction.OrderId);
                    if (order != null)
                    {
                        order.Status = "cancelled";
                        order.PaymentProcessed = false;
                        await _altDataContext.UpdateAsync(order);
                        await _logger.LogAsync($"Order {transaction.OrderId} cancelled due to refund");
                    }
                }

                return new Response { Success = true, Data = refund };
            }
            else
            {
                return new Response { Success = false, Error = "Refund failed" };
            }
        }
        catch (StripeException ex)
        {
            await _logger.LogAsync($"Stripe error during refund: {ex.StripeError.Message}");
            return new Response { Success = false, Error = $"Stripe error: {ex.StripeError.Message}" };
        }
        catch (Exception ex)
        {
            await _logger.LogAsync($"Error during refund: {ex}");
            return new Response { Success = false, Error = $"Unexpected error: {ex.Message}" };
        }
    }

    /// <summary>
    /// Verifies payment status with fallback logic
    /// Used when webhook fails or for manual verification
    /// </summary>
    public async Task<Response> VerifyAndUpdatePaymentStatusAsync(string orderId)
    {
        try
        {
            // Get payment transaction by order ID
            var transaction = await _paymentTransactionService.GetTransactionByOrderIdAsync(orderId);
            if (transaction == null)
            {
                return new Response { Success = false, Error = "Payment transaction not found" };
            }

            // Check if already processed (idempotency)
            if (transaction.Status == "succeeded")
            {
                return new Response
                {
                    Success = true,
                    Data = new { Status = transaction.Status, Message = "Payment already processed" }
                };
            }

            // Verify with Stripe
            var isVerified = await VerifyPaymentAsync(transaction.PaymentIntentId);

            if (isVerified)
            {
                // Update transaction status
                await _paymentTransactionService.UpdateTransactionStatusAsync(
                    transaction.PaymentIntentId,
                    "succeeded");

                // Update order status
                var order = await _altDataContext.Orders.FirstOrDefaultAsync(o => o.Id == orderId);
                if (order != null)
                {
                    order.PaymentProcessed = true;
                    order.Status = "confirmed";
                    await _altDataContext.UpdateAsync(order);
                }

                return new Response
                {
                    Success = true,
                    Data = new { Status = "succeeded", Message = "Payment verified and order updated" }
                };
            }
            else
            {
                return new Response
                {
                    Success = false,
                    Error = "Payment verification failed"
                };
            }
        }
        catch (Exception ex)
        {
            await _logger.LogAsync($"Error verifying payment status: {ex}");
            return new Response { Success = false, Error = $"Verification error: {ex.Message}" };
        }
    }

    public async Task<Response> GetBalanceAsync()
    {
        try
        {
            var gateway = await GetActiveGatewayAsync();
            StripeConfiguration.ApiKey = gateway.SecretKey;

            var service = new BalanceService();
            var balance = await service.GetAsync();

            // Assuming we want available balance in USD
            var availableUsd = balance.Available.FirstOrDefault(b => b.Currency == "usd")?.Amount ?? 0;
            var pendingUsd = balance.Pending.FirstOrDefault(b => b.Currency == "usd")?.Amount ?? 0;

            return new Response
            {
                Success = true,
                Data = new
                {
                    Available = availableUsd / 100m,
                    Pending = pendingUsd / 100m
                }
            };
        }
        catch (StripeException ex)
        {
            return new Response { Success = false, Error = $"Stripe error: {ex.StripeError.Message}" };
        }
        catch (Exception ex)
        {
            return new Response { Success = false, Error = $"Unexpected error: {ex.Message}" };
        }
    }

    // Additional methods for subscriptions (not in interface, but added for completeness as per request)
    // These can be called directly or extend the interface in production

    public async Task<Response> CreateSubscriptionAsync(string customerEmail, string paymentMethodId, string priceId)
    {
        // Assuming priceId is for a recurring product/plan created in Stripe dashboard
        try
        {
            var gateway = await GetActiveGatewayAsync();
            StripeConfiguration.ApiKey = gateway.SecretKey;

            // Create customer if not exists
            var customerOptions = new CustomerCreateOptions
            {
                Email = customerEmail,
                PaymentMethod = paymentMethodId,
            };
            var customerService = new CustomerService();
            var customer = await customerService.CreateAsync(customerOptions);

            var subscriptionOptions = new SubscriptionCreateOptions
            {
                Customer = customer.Id,
                Items = new List<SubscriptionItemOptions>
                {
                    new SubscriptionItemOptions { Price = priceId }
                },
                DefaultPaymentMethod = paymentMethodId,
            };

            var subscriptionService = new SubscriptionService();
            var subscription = await subscriptionService.CreateAsync(subscriptionOptions);

            return new Response
            {
                Success = true,
               // Data = new { SubscriptionId = subscription.Id, ClientSecret = subscription.LatestInvoice.PaymentIntent?.ClientSecret }
            };
        }
        catch (StripeException ex)
        {
            return new Response { Success = false, Error = $"Stripe error: {ex.StripeError.Message}" };
        }
        catch (Exception ex)
        {
            return new Response { Success = false, Error = $"Unexpected error: {ex.Message}" };
        }
    }

    public async Task<bool> CancelSubscriptionAsync(string subscriptionId)
    {
        try
        {
            var gateway = await GetActiveGatewayAsync();
            StripeConfiguration.ApiKey = gateway.SecretKey;

            var service = new SubscriptionService();
            var subscription = await service.CancelAsync(subscriptionId);

            return subscription.Status == "canceled";
        }
        catch (Exception)
        {
            return false;
        }
    }

    // Add more subscription-related methods as needed, e.g., UpdateSubscription, ListSubscriptions, etc.
}