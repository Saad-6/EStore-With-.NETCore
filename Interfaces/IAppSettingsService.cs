using EStore.DTOs;
using EStore.Models;

namespace EStore.Interfaces;

public interface IAppSettingsService
{
    public string BaseUrl { get;  }
    Task<Response> AddOrUpdateActiveCurrencyAsync(CurrencyDTO currencyDTO);
    Task<Response> UpdateDeliverySettingsAsync(DeliveryDTO dto);
    Task<DeliveryDTO> GetDeliverySettingsAsync();
    Task<CurrencyDTO> GetCurrencySettingsAsync();
    Task SeedDeliverySettingsAsync();
}
