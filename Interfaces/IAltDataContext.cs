using EStore.Entities;
using LinqToDB;
using LinqToDB.Data;

namespace EStore.Interfaces;

public interface IAltDataContext : IDataContext // Inherit from IDataContext for common LINQ to DB operations
{
    ITable<OTPEntity> OTPs { get; }
    ITable<LogEntity> Logs { get; }
    ITable<FAQEntity> FAQs { get; }
    ITable<SEOEntity> SEOs { get; }
    ITable<IconEntity> Icons { get; }
    ITable<LinkEntity> Links { get; }
    ITable<UserEntity> Users { get; }
    ITable<FontEntity> Fonts { get; }
    ITable<RoleEntity> Roles { get; }
    ITable<PageEntity> Pages { get; }
    ITable<CityEntity> Cities { get; }
    ITable<StateEntity> States { get; }
    ITable<OrderEntity> Orders { get; }
    ITable<FooterEntity> Footers { get; }
    ITable<RegionEntity> Regions { get; }
    ITable<ReviewEntity> Reviews { get; }
    ITable<ProductEntity> Products { get; }
    ITable<VariantEntity> Variants { get; }
    ITable<AddressEntity> Addresses { get; }
    ITable<TopStripEntity> TopStrips { get; }
    ITable<DiscountEntity> Discounts { get; }
    ITable<CartItemEntity> CartItems { get; }
    ITable<CurrencyEntity> Currencies { get; }
    ITable<CategoryEntity> Categories { get; }
    ITable<StripTextEntity> StripTexts { get; }
    ITable<UserQueryEntity> UserQueries { get; }
    ITable<NavigationEntity> Navigations { get; }
    ITable<BaseLayoutEntity> BaseLayouts { get; }
    ITable<DeliveryEntity> DeliverySettings { get; }
    ITable<NewArrivalsEntity> NewArrivals { get; }
    ITable<ProductImageEntity> ProductImages { get; }
    ITable<StoreSettingsEntity> StoreSettings { get; }
    ITable<VariantOptionEntity> VariantOptions { get; }
    ITable<HeroCarouselEntity> HomePageCarousels { get; }
    ITable<PaymentGatewayEntity> PaymentGateways { get; }
    ITable<HomePageLayoutEntity> HomePageLayouts { get; }
    ITable<SimpleCategoryEntity> HomePageCategories { get; }
    ITable<SelectedVariantEntity> SelectedVariants { get; }
    ITable<FeauturedProductEntity> FeaturedProducts { get; }
    ITable<HomePageSettingsEntity> HomePageSettings { get; }
    ITable<EmailConfigurationEntity> EmailConfiguration { get; }
    
     Task<DataConnectionTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);

    // Synchronous transaction method (already on IDataContext/DataConnection)
    DataConnectionTransaction BeginTransaction();
    Task BulkCopyAsync<T>(IEnumerable<T> items, BulkCopyType copyType = BulkCopyType.Default, CancellationToken cancellationToken = default) where T : class;
}