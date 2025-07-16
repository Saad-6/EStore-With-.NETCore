namespace EStore.Interfaces;

public interface IStaticIdsService
{
    Task<int> GetFooterIdAsync();
    Task<int> GetNavigationIdAsync();
    Task<int> GetStripIdAsync();
    Task<int> GetDeliverySettingsIdAsync();
    Task<int> GetEmailConfigurationIdAsync();
    Task<int> GetPaymentMethodIdAsync();
}
