using EStore.Entities;
using EStore.Interfaces;
using LinqToDB;
using LinqToDB.Data;

namespace EStore.Data;

public class AltDataContext : DataConnection, IAltDataContext
{
    public AltDataContext(DataOptions options) : base(options) { }
    public ITable<OTPEntity> OTPs => this.GetTable<OTPEntity>();
    public ITable<LogEntity> Logs => this.GetTable<LogEntity>();
    public ITable<FAQEntity> FAQs => this.GetTable<FAQEntity>();
    public ITable<SEOEntity> SEOs => this.GetTable<SEOEntity>();
    public ITable<IconEntity> Icons => this.GetTable<IconEntity>();
    public ITable<LinkEntity> Links => this.GetTable<LinkEntity>();
    public ITable<UserEntity> Users => this.GetTable<UserEntity>();
    public ITable<FontEntity> Fonts => this.GetTable<FontEntity>();
    public ITable<RoleEntity> Roles => this.GetTable<RoleEntity>();
    public ITable<PageEntity> Pages => this.GetTable<PageEntity>();
    public ITable<CityEntity> Cities => this.GetTable<CityEntity>();
    public ITable<StateEntity> States => this.GetTable<StateEntity>();
    public ITable<OrderEntity> Orders => this.GetTable<OrderEntity>();
    public ITable<FooterEntity> Footers => this.GetTable<FooterEntity>();
    public ITable<RegionEntity> Regions => this.GetTable<RegionEntity>();
    public ITable<ReviewEntity> Reviews => this.GetTable<ReviewEntity>();
    public ITable<ProductEntity> Products => this.GetTable<ProductEntity>();
    public ITable<VariantEntity> Variants => this.GetTable<VariantEntity>();
    public ITable<AddressEntity> Addresses => this.GetTable<AddressEntity>();
    public ITable<TopStripEntity> TopStrips => this.GetTable<TopStripEntity>();
    public ITable<DiscountEntity> Discounts => this.GetTable<DiscountEntity>();
    public ITable<CartItemEntity> CartItems => this.GetTable<CartItemEntity>();
    public ITable<CurrencyEntity> Currencies => this.GetTable<CurrencyEntity>();
    public ITable<CategoryEntity> Categories => this.GetTable<CategoryEntity>();
    public ITable<StripTextEntity> StripTexts => this.GetTable<StripTextEntity>();
    public ITable<UserQueryEntity> UserQueries => this.GetTable<UserQueryEntity>();
    public ITable<NavigationEntity> Navigations => this.GetTable<NavigationEntity>();
    public ITable<BaseLayoutEntity> BaseLayouts => this.GetTable<BaseLayoutEntity>();
    public ITable<DeliveryEntity> DeliverySettings => this.GetTable<DeliveryEntity>();
    public ITable<NewArrivalsEntity> NewArrivals => this.GetTable<NewArrivalsEntity>();
    public ITable<ProductImageEntity> ProductImages => this.GetTable<ProductImageEntity>();
    public ITable<StoreSettingsEntity> StoreSettings => this.GetTable<StoreSettingsEntity>();
    public ITable<VariantOptionEntity> VariantOptions => this.GetTable<VariantOptionEntity>();
    public ITable<HeroCarouselEntity> HomePageCarousels => this.GetTable<HeroCarouselEntity>();
    public ITable<PaymentGatewayEntity> PaymentGateways => this.GetTable<PaymentGatewayEntity>();
    public ITable<HomePageLayoutEntity> HomePageLayouts => this.GetTable<HomePageLayoutEntity>();
    public ITable<SimpleCategoryEntity> HomePageCategories => this.GetTable<SimpleCategoryEntity>();
    public ITable<SelectedVariantEntity> SelectedVariants => this.GetTable<SelectedVariantEntity>();
    public ITable<FeauturedProductEntity> FeaturedProducts => this.GetTable<FeauturedProductEntity>();
    public ITable<HomePageSettingsEntity> HomePageSettings => this.GetTable<HomePageSettingsEntity>();
    public ITable<EmailConfigurationEntity> EmailConfiguration => this.GetTable<EmailConfigurationEntity>();
    
    public async Task BulkCopyAsync<T>(
        IEnumerable<T> items,
        BulkCopyType copyType = BulkCopyType.Default,
        CancellationToken cancellationToken = default)
        where T : class
    {
        // 1. Create BulkCopyOptions from your BulkCopyType
        var options = new BulkCopyOptions
        {
            BulkCopyType = copyType
            // You can add other options here if needed, e.g.,
            // MaxBatchSize = 1000,
            // KeepIdentity = true,
            // TableExpression = table => ((ITable<T>)table).TableName, // Example for dynamic table name
        };

        // 2. Call the DataConnectionExtensions.BulkCopyAsync using the options object
        // The type argument <T> is now explicitly inferred from `items`.
        // The second argument is now clearly BulkCopyOptions.
         await DataConnectionExtensions.BulkCopyAsync(this, options, items, cancellationToken);
    }



    
}
