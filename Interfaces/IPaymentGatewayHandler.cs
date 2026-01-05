using EStore.Entities;
using EStore.Models;

namespace EStore.Interfaces
{
    public interface IPaymentGatewayHandler
    {
        Task<PaymentGatewayEntity> GetActiveEPaymentMethodAsync();
        Task<Response> UpdatePaymentMethodAsync(PaymentGatewayEntity entity);
    }
}
