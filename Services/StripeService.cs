using EStore.Entities;
using EStore.Interfaces;
using EStore.Models;
using EStore.Models.Order;
using Stripe;

namespace EStore.Services;

public class StripePaymentGateway : IPaymentGateway
{
    private readonly IPaymentGatewayHandler _paymentGatewayHandler;
    private readonly IAltDataContext _altDataContext; // Injected for potential DB updates in webhooks, etc.

    public StripePaymentGateway(IPaymentGatewayHandler paymentGatewayHandler, IAltDataContext altDataContext)
    {
        _paymentGatewayHandler = paymentGatewayHandler;
        _altDataContext = altDataContext;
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
            StripeConfiguration.ApiKey = gateway.SecretKey; // Assuming SecretKey property

            var amount = (long)(orderDto.Total * 100); // Convert to cents
            var currency = "usd"; // Configurable in production, perhaps from app settings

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

            return new Response
            {
                Success = true,
                Data = new { ClientSecret = paymentIntent.ClientSecret }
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

    public async Task<bool> VerifyPaymentAsync(string paymentId)
    {
        try
        {
            var gateway = await GetActiveGatewayAsync();
            StripeConfiguration.ApiKey = gateway.SecretKey;

            var service = new PaymentIntentService();
            var paymentIntent = await service.GetAsync(paymentId);

            return paymentIntent.Status == "succeeded";
        }
        catch (Exception)
        {
            return false;
        }
    }

    public async Task<bool> HandleWebhookAsync(HttpRequest request)
    {
        try
        {
            var gateway = await GetActiveGatewayAsync();
            StripeConfiguration.ApiKey = gateway.SecretKey;
            var webhookSecret = gateway.WebhookSecret; // Assuming WebhookSecret property

            var json = await new StreamReader(request.Body).ReadToEndAsync();
            Event stripeEvent;

            try
            {
                stripeEvent = EventUtility.ConstructEvent(
                    json,
                    request.Headers["Stripe-Signature"],
                    webhookSecret
                );
            }
            catch (StripeException)
            {
                return false; // Invalid signature
            }

            // Handle the event
            //switch (stripeEvent.Type)
            //{
            //    case Events.PaymentIntentSucceeded:
            //        var paymentIntent = stripeEvent.Data.Object as PaymentIntent;
            //        // TODO: Update order status in DB using _altDataContext
            //        // e.g., Find order by metadata, set to Paid
            //        // var userId = paymentIntent.Metadata["UserId"];
            //        // await _altDataContext.Orders.Where(o => o.UserId == userId && o.Status == "Pending").Set(o => o.Status, "Paid").UpdateAsync();
            //        break;

            //    case Events.PaymentIntentPaymentFailed:
            //        // TODO: Handle failure, update order to Failed
            //        break;

            //    case Events.ChargeRefunded:
            //        // TODO: Handle refund
            //        break;

            //    // Add more event handlers as needed for production
            //    default:
            //        // Unhandled event
            //        break;
            //}

            return true;
        }
        catch (Exception)
        {
            return false;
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
                // TODO: Update order status to Refunded in DB
                return new Response { Success = true, Data = refund };
            }
            else
            {
                return new Response { Success = false, Error = "Refund failed" };
            }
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