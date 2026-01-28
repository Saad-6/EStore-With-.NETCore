using EStore.Data;
using EStore.Entities;
using EStore.Interfaces;
using LinqToDB;

namespace EStore.Services;

public class PaymentTransactionService : IPaymentTransactionService
{
    private readonly IAltDataContext _dataContext;
    private readonly ILogRepository _logger;

    public PaymentTransactionService(IAltDataContext dataContext, ILogRepository logger)
    {
        _dataContext = dataContext;
        _logger = logger;
    }

    public async Task<PaymentTransactionEntity> CreateTransactionAsync(
        string orderId,
        string paymentIntentId,
        string paymentMethod,
        decimal amount,
        string currency,
        string clientSecret,
        string idempotencyKey)
    {
        try
        {
            var transaction = new PaymentTransactionEntity
            {
                OrderId = orderId,
                PaymentIntentId = paymentIntentId,
                PaymentMethod = paymentMethod,
                Amount = amount,
                Currency = currency,
                Status = "pending",
                ClientSecret = clientSecret,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IdempotencyKey = idempotencyKey
            };

            await _dataContext.InsertAsync(transaction);
            return transaction;
        }
        catch (Exception ex)
        {
            await _logger.LogAsync($"Error creating payment transaction: {ex}");
            throw;
        }
    }

    public async Task<PaymentTransactionEntity?> GetTransactionByOrderIdAsync(string orderId)
    {
        try
        {
            return await _dataContext.PaymentTransactions
                .FirstOrDefaultAsync(t => t.OrderId == orderId);
        }
        catch (Exception ex)
        {
            await _logger.LogAsync($"Error fetching transaction by OrderId: {ex}");
            return null;
        }
    }

    public async Task<PaymentTransactionEntity?> GetTransactionByPaymentIntentIdAsync(string paymentIntentId)
    {
        try
        {
            return await _dataContext.PaymentTransactions
                .FirstOrDefaultAsync(t => t.PaymentIntentId == paymentIntentId);
        }
        catch (Exception ex)
        {
            await _logger.LogAsync($"Error fetching transaction by PaymentIntentId: {ex}");
            return null;
        }
    }

    public async Task<PaymentTransactionEntity?> GetTransactionByIdempotencyKeyAsync(string idempotencyKey)
    {
        try
        {
            return await _dataContext.PaymentTransactions
                .FirstOrDefaultAsync(t => t.IdempotencyKey == idempotencyKey);
        }
        catch (Exception ex)
        {
            await _logger.LogAsync($"Error fetching transaction by IdempotencyKey: {ex}");
            return null;
        }
    }

    public async Task<bool> UpdateTransactionStatusAsync(string paymentIntentId, string status, string? failureReason = null)
    {
        try
        {
            var transaction = await GetTransactionByPaymentIntentIdAsync(paymentIntentId);
            if (transaction == null)
            {
                 await _logger.LogAsync($"Transaction not found for PaymentIntentId: {paymentIntentId}");
                return false;
            }

            transaction.Status = status;
            transaction.UpdatedAt = DateTime.UtcNow;

            if (!string.IsNullOrEmpty(failureReason))
            {
                transaction.FailureReason = failureReason;
            }

            await _dataContext.UpdateAsync(transaction);
            return true;
        }
        catch (Exception ex)
        {
            await _logger.LogAsync($"Error updating transaction status: {ex}");
            return false;
        }
    }

    public async Task<bool> IsPaymentAlreadyProcessedAsync(string paymentIntentId)
    {
        try
        {
            var transaction = await GetTransactionByPaymentIntentIdAsync(paymentIntentId);
            return transaction != null && transaction.Status == "succeeded";
        }
        catch (Exception ex)
        {
            await _logger.LogAsync($"Error checking payment processed status: {ex}");
            return false;
        }
    }
}
