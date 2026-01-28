
using EStore.Data;
using EStore.Interfaces;
using EStore.Services;
using EStore.Utility;
using LinqToDB;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace EStore.Startup;
public static class ServiceExtensions
{
    public static void AddCustomServices(this IServiceCollection services, IConfiguration configuration)
    {
        
        //Linq2Db Config
        var connectionString = GetConnectionString(configuration);
        var options = new DataOptions()
                       .UsePostgreSQL(connectionString);
//                       .UseConnectionString(connectionString);

        // Register AltDataContext with the configured options
        services.AddScoped<IAltDataContext, AltDataContext>(_ => new AltDataContext(options));
        
        // Services or Helpers using linq2db

        services.AddScoped<Mapper>();
        services.AddTransient<CatalogSeedService>();
        services.AddTransient<MigrationExtension>(); 
        services.AddScoped<IFaqService,FaqService>();
        services.AddScoped<IFontService,FontService>();
        services.AddScoped<ILinkService,LinkService>();
        services.AddScoped<IPageService, PageService>();
        services.AddScoped<IFileHandler, FileHandler>();
        services.AddScoped<IStripService,StripService>();
        services.AddScoped<IEmailService,EmailService>();
        services.AddScoped<IAnalyticsService,Analytics>();
        services.AddScoped<IReviewService,ReviewService>();
        services.AddScoped<IFooterService,FooterService>();
        services.AddScoped<ILogRepository,LogRepository>();
        services.AddScoped<IAuthRepository,AuthRepository>();
        services.AddScoped<IContactService, ContactService>();
        services.AddScoped<IOrderRepository,OrderRepository>();
        services.AddScoped<IStaticIdsService,StaticIdService>();
        services.AddScoped<IProductRepository,ProductRepository>();
        services.AddScoped<INavigationService,NavigationService>();
        services.AddScoped<IPaymentGateway, StripePaymentGateway>();
        services.AddScoped<IPaymentTransactionService, PaymentTransactionService>();
        services.AddScoped<ICategoryRepository,CategoryRepository>();
        services.AddScoped<IAppSettingsService, AppSettingsService>();
        services.AddScoped<IPaymentGatewayHandler,PaymentGatewayHandler>();
        services.AddScoped<IPaymentGatewayFactory, PaymentGatewayFactory>();
        services.AddScoped(typeof(IRepository<>), typeof(EntityRepository<>));

        // Background Services
        services.AddHostedService<AbandonedPaymentCleanupService>();

        // CORS
        services.AddCors();
        
        // JWT Authentication
        ConfigureJwtAuthentication(services, configuration);
    }
    private static void ConfigureJwtAuthentication(IServiceCollection services, IConfiguration configuration)
    {
        var key = configuration.GetValue<string>("ApiResponse:SecretKey");
        services.AddAuthentication(u =>
        {
            u.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            u.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        }).AddJwtBearer(u =>
        {
            u.SaveToken = true;
            u.RequireHttpsMetadata = false;
            u.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(key)),
                ValidateIssuer = false,
                ValidateAudience = false
            };
        });
    }
    private static string GetConnectionString(IConfiguration configuration)
    {
        return configuration.GetConnectionString("DefaultConnection");
    }
}
