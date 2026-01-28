using EStore.Interfaces;
using LinqToDB;
using System.Threading.Tasks;

namespace EStore.Services;

public class PaymentGatewayFactory : IPaymentGatewayFactory
{
    private readonly IAltDataContext _altDataContext;
    private readonly ILogRepository _logger;
    private readonly IPaymentGatewayHandler _handler;
    private readonly IAppSettingsService _appSettingsService;
    private readonly IPaymentTransactionService _paymentTransactionService;
    public PaymentGatewayFactory(IAltDataContext altDataContext, ILogRepository logger, IPaymentGatewayHandler handler, IAppSettingsService appSettingsService, IPaymentTransactionService paymentTransactionService)
    {
        _altDataContext = altDataContext;
        _logger = logger;
        _handler = handler;
        _appSettingsService = appSettingsService;
        _paymentTransactionService = paymentTransactionService;
    }
    public async Task<IPaymentGateway> GetPaymentGatewayAsync()
    {
        try
        {
            var paymentGatewat = await _altDataContext.PaymentGateways.FirstOrDefaultAsync(m => m.IsActive);
            if (paymentGatewat == null) throw new Exception("No active payment gateway found.");
            if (paymentGatewat.Name.ToLower() == "stripe")
            {
                return new StripePaymentGateway(_handler, _altDataContext, _appSettingsService, _paymentTransactionService, _logger);
            }

            throw new Exception("This particular payment gateway is not implemented.");
        }
        catch (Exception ex)
        {
            await _logger.LogAsync($"Error in PaymentGatewayFactory: {ex.Message}");
            throw;
        }

    }
}
