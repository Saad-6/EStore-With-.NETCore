namespace EStore.Interfaces;

public interface IStaticIdsService
{
    public int FooterId { get; }
    public int NavigationId { get; }
    public int StripId { get; }
    public int DeliverySettingsId {get; }
    public int EmailConfigurationId {get; }

}
