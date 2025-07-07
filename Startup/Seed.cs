using EStore.Interfaces;
using EStore.Services;
using Microsoft.AspNetCore.Components.Routing;

namespace EStore.Startup;

public class Seed
{
    private const string DIRECTORY = "StaticFiles";
    private const string SUB_DIRECTORY = "data/sample-products.json";
    public static async Task SeedData(IServiceProvider serviceProvider)
    {
        using (var scope = serviceProvider.CreateScope())
        {
            // Generate Scope For Each Service
            var footerService = scope.ServiceProvider.GetRequiredService<IFooterService>();
            var linkService = scope.ServiceProvider.GetRequiredService<ILinkService>();
            var navigationService = scope.ServiceProvider.GetRequiredService<INavigationService>();
            var appSettingsService = scope.ServiceProvider.GetRequiredService<IAppSettingsService>();
            var authService = scope.ServiceProvider.GetRequiredService<IAuthRepository>();
            var layoutService = scope.ServiceProvider.GetRequiredService<ILayoutRepository>();
            var topStripService = scope.ServiceProvider.GetRequiredService<IStripService>();
            var catalogSeedService = scope.ServiceProvider.GetRequiredService<CatalogSeedService>();
            // Seed all supported links (home/products/blog/faq...)
            await linkService.SeedLinksAsync();
            
            // Seed Default Navigation And Assign The Navigation Links
            await navigationService.SeedNavigationAsync();
            
            // Seed Default Footer And Assign The Footer Links
            await footerService.SeedFooterAsync();
            
            // Seed Default App Settings
            await appSettingsService.SeedDefaultSettingsAsync();

            // Seed User Roles
            await authService.SeedRolesAsync();
            
            // Seed Home Page
            await layoutService.SeedLayout();
            
            // Seed Top Strip
            await topStripService.SeedTopStrip();
            
            var path = DIRECTORY + "/" + SUB_DIRECTORY;
            // Seed Categories and Products
            await catalogSeedService.SeedProductsAndCategoriesFromJsonAsync(path);
            
            // Seed Aboutus and T&C Pages
            
        }

  
    }

}
