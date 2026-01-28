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
        return await _altDataContext.PaymentGateways.OrderByDescending(m=>m.CreatedAt).FirstOrDefaultAsync(m=>m.IsActive);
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
            var existing = await _altDataContext.PaymentGateways
                .FirstOrDefaultAsync(m => m.Id == entity.Id);

            if (existing == null)
            {
                return new Response { Success = false, Error = "No existing payment with such credentials found" };
            }

            // Update only the fields that should change, preserve CreatedAt and keep IsActive=true
            existing.Name = entity.Name;
            existing.SecretKey = entity.SecretKey;
            existing.PublicKey = entity.PublicKey;
            existing.WebhookSecret = entity.WebhookSecret;
            existing.IsActive = true; // Always keep active when updating through this endpoint
            existing.UpdatedAt = DateTime.UtcNow;

            await _altDataContext.UpdateAsync(existing);

        }
        var settings = await _appSettingsService.GetGeneralSettingsAsync();
        settings.EPaymentSetup = true;
        await _altDataContext.UpdateAsync(settings);
        return new Response();
    }
}
