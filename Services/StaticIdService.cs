using EStore.Entities;
using EStore.Interfaces;

namespace EStore.Services;

public class StaticIdService : IStaticIdsService
{
    public int FooterId { get; private set; } 
    public int NavigationId { get; private set; } 
    public int StripId { get; private set; }
    public int DeliverySettingsId { get; private set; }
    public int EmailConfigurationId { get; private set; }

    public StaticIdService(IRepository<FooterEntity> footerService,
        IRepository<TopStripEntity> stripService,
        IRepository<NavigationEntity> navService,
        IRepository<DeliveryEntity> deliveryService,
        IRepository<EmailConfigurationEntity> emailService)
    {
        FooterId = footerService.FirstOrDefaultAsync().Result?.Id ?? 0;
        StripId = stripService.FirstOrDefaultAsync().Result?.Id ?? 0;
        NavigationId = navService.FirstOrDefaultAsync()?.Result?.Id ?? 0;
        DeliverySettingsId = deliveryService.FirstOrDefaultAsync()?.Result?.Id ?? 0;
        EmailConfigurationId = emailService.FirstOrDefaultAsync()?.Result?.Id ?? 0;
    }

}
