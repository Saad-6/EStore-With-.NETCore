using EStore.Entities;
using EStore.Interfaces;
using EStore.Models;
using LinqToDB;

namespace EStore.Services;

public class PaymentGatewayHandler : IPaymentGatewayHandler
{
    private readonly IAltDataContext _altDataContext;
    private readonly IAppSettingsService _appSettingsService;

    public PaymentGatewayHandler(IAltDataContext altDataContext, IAppSettingsService appSettingsService)
    {
        _altDataContext = altDataContext;
        _appSettingsService = appSettingsService;
    }
    public async Task<PaymentGatewayEntity> GetActiveEPaymentMethodAsync()
    {
        return await _altDataContext.PaymentGateways.FirstOrDefaultAsync();
    }

    public async Task<Response> UpdatePaymentMethodAsync(PaymentGatewayEntity entity)
    {
        if(entity == null)
        {
            return new Response { Success = false, Error = "Payment model cannot be null"};
        }
        // Create
        if(entity.Id == 0)
        {
  
            entity.IsActive = true;
            await _altDataContext.InsertAsync(entity);

        }
        // Update
        else
        {
            var exists = await _altDataContext.PaymentGateways
                .AnyAsync(m => m.Id == entity.Id);

            if (!exists)
            {
                return new Response { Success = false, Error = "No existing payment with such credentials found" };
            }

            entity.UpdatedAt = DateTime.UtcNow;
            await _altDataContext.UpdateAsync(entity);

        }
        var settings = await _appSettingsService.GetGeneralSettingsAsync();
        settings.EPaymentSetup = true;
        await _altDataContext.UpdateAsync(settings);
        return new Response();
    }
}
