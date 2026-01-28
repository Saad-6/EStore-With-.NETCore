using EStore.Entities;
using EStore.Models;

namespace EStore.Interfaces;

public interface IPaymentTransactionService
{
    Task<PaymentTransactionEntity> CreateTransactionAsync(
        string orderId,
        string paymentIntentId,
        string paymentMethod,
        decimal amount,
        string currency,
        string clientSecret,
        string idempotencyKey);

    Task<PaymentTransactionEntity?> GetTransactionByOrderIdAsync(string orderId);
    Task<PaymentTransactionEntity?> GetTransactionByPaymentIntentIdAsync(string paymentIntentId);
    Task<PaymentTransactionEntity?> GetTransactionByIdempotencyKeyAsync(string idempotencyKey);
    Task<bool> UpdateTransactionStatusAsync(string paymentIntentId, string status, string? failureReason = null);
    Task<bool> IsPaymentAlreadyProcessedAsync(string paymentIntentId);
}
