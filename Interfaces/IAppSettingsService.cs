using EStore.DTOs;
using EStore.Entities;
using EStore.Models;

namespace EStore.Interfaces;

public interface IAppSettingsService
{
    public string BaseUrl { get;  }
    Task<Response> SetUpStoreDetails(StoreSetupDto model);
    Task<Response> AddOrUpdateActiveCurrencyAsync(CurrencyDTO currencyDTO);
    Task<Response> UpdateDeliverySettingsAsync(DeliveryDTO dto);
    Task<StoreSettingsEntity> AddOrUpdateGeneralSettingsAsync(StoreSettingsDTO dto);
    Task<StoreSettingsEntity> GetGeneralSettingsAsync();
    Task<DeliveryDTO> GetDeliverySettingsAsync();
    Task<CurrencyDTO> GetCurrencySettingsAsync();
    Task SeedDefaultSettingsAsync();
    Task<bool> IsSiteSetupComplete();
    Task<bool> IsEmailSetupComplete();
    Task<bool> EPaymentIsConfiguredAsync();
    Task DisableEPaymentMethodAsync();
    Task<bool> ActivateEmailSetup();
    Task DisableSmtpEmailAsync();
}
