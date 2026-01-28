namespace EStore.Interfaces;

public interface IPaymentGatewayFactory
{
    Task<IPaymentGateway> GetPaymentGatewayAsync();
}

