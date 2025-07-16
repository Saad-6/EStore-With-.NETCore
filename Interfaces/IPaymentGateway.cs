using EStore.Entities;
using EStore.Models;
using EStore.Models.Order;

namespace EStore.Interfaces;

public interface IPaymentGateway
{

    // Creates a payment session and returns required info (URL or client secret)
    Task<Response> CreatePaymentAsync(OrderCreateDto orderDto);

    // Optional: called after redirect back or webhook
    Task<bool> VerifyPaymentAsync(string paymentId);

    // Optional: process webhook
    Task<bool> HandleWebhookAsync(HttpRequest request);
    Task<PaymentGatewayEntity> GetActiveEPaymentMethodAsync();
    Task<Response> UpdatePaymentMethodAsync(PaymentGatewayEntity entity);
    Task<Response> RefundAsync(string paymentId);

}
