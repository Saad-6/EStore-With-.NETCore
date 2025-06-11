using EStore.Interfaces;
using Microsoft.AspNetCore.Components.Routing;

namespace EStore.Startup;

public class Seed
{
    public static async Task SeedData(IServiceProvider serviceProvider)
    {
        using (var scope = serviceProvider.CreateScope())
        {
            // Generate Scope For Each Service
            var footerService = scope.ServiceProvider.GetRequiredService<IFooterService>();
            var linkService = scope.ServiceProvider.GetRequiredService<ILinkService>();
            var stripService = scope.ServiceProvider.GetRequiredService<IStripService>();
            var navigationService = scope.ServiceProvider.GetRequiredService<INavigationService>();
            var appSettingsService = scope.ServiceProvider.GetRequiredService<IAppSettingsService>();
            var authService = scope.ServiceProvider.GetRequiredService<IAuthRepository>();

            // Seed all supported links (home/products/blog/faq...)
            await linkService.SeedLinksAsync();

            // Seed Default Footer And Assign The Footer Links
            await footerService.SeedFooterAsync();

            // Seed Default Navigation And Assign The Navigation Links
            await navigationService.SeedNavigationAsync();

            // Seed Default App Settings
            await appSettingsService.SeedDefaultSettingsAsync();

            // Seed User Roles
            await authService.SeedRolesAsync();
        }
    }

}
