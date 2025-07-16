using EStore.Entities;
using EStore.Interfaces;

namespace EStore.Services;

public class StaticIdService : IStaticIdsService
{
    private readonly IRepository<FooterEntity> _footerService;
    private readonly IRepository<TopStripEntity> _stripService;
    private readonly IRepository<NavigationEntity> _navService;
    private readonly IRepository<DeliveryEntity> _deliveryService;
    private readonly IRepository<EmailConfigurationEntity> _emailService;
    private readonly IRepository<PaymentGatewayEntity> _paymentService;

    public StaticIdService(
        IRepository<FooterEntity> footerService,
        IRepository<TopStripEntity> stripService,
        IRepository<NavigationEntity> navService,
        IRepository<DeliveryEntity> deliveryService,
        IRepository<EmailConfigurationEntity> emailService,
        IRepository<PaymentGatewayEntity> paymentService)
    {
        _footerService = footerService;
        _stripService = stripService;
        _navService = navService;
        _deliveryService = deliveryService;
        _emailService = emailService;
        _paymentService = paymentService;
    }

    public async Task<int> GetFooterIdAsync() => (await _footerService.FirstOrDefaultAsync())?.Id ?? 0;
    public async Task<int> GetNavigationIdAsync() => (await _navService.FirstOrDefaultAsync())?.Id ?? 0;
    public async Task<int> GetStripIdAsync() => (await _stripService.FirstOrDefaultAsync())?.Id ?? 0;
    public async Task<int> GetDeliverySettingsIdAsync() => (await _deliveryService.FirstOrDefaultAsync())?.Id ?? 0;
    public async Task<int> GetEmailConfigurationIdAsync() => (await _emailService.FirstOrDefaultAsync())?.Id ?? 0;
    public async Task<int> GetPaymentMethodIdAsync() => (await _paymentService.FirstOrDefaultAsync())?.Id ?? 0;
}

