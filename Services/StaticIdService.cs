using EStore.Entities;
using EStore.Interfaces;

namespace EStore.Services;

public class StaticIdService : IStaticIdsService
{
    public int FooterId { get; private set; } 
    public int NavigationId { get; private set; } 
    public int StripId { get; private set; }
    public StaticIdService(IRepository<FooterEntity> footerService, IRepository<TopStripEntity> stripService, IRepository<NavigationEntity> navService)
    {
        FooterId = footerService.FirstOrDefaultAsync().Result?.Id ?? 0;
        StripId = stripService.FirstOrDefaultAsync().Result?.Id ?? 0;
        NavigationId = navService.FirstOrDefaultAsync()?.Result?.Id ?? 0;
    }

}
