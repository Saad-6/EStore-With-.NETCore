
using EStore.DTOs;
using EStore.Entities;
using EStore.Interfaces;
using EStore.Models;
using LinqToDB;

namespace EStore.Services;

public class NavigationService : INavigationService
{
    private readonly IAltDataContext _context;
    private readonly ILogRepository _logger;
    private readonly IStaticIdsService _staticIds;
    Response response = new();

    public NavigationService(IAltDataContext context, ILogRepository logger, IStaticIdsService staticIds)
    {
        _context = context;
        _logger = logger;
        _staticIds = staticIds;
    }

    public async Task<Response> ActivateNavigationLink(int linkId)
    {
        return await UpdateLinkStatus(linkId, active: true);
    }

    public async Task<Response> DeActivateNavigationLink(int linkId)
    {
        return await UpdateLinkStatus(linkId, active: false);
    }

    public async Task<NavigationDTO> GetNavigation()
    {
        var navigation = await _context.Navigations.FirstOrDefaultAsync();
        var links = new List<LinkEntity>();
        if (navigation.IsAllCategories)
        {
            ///////////////////////// YET TO BE IMPLEMENTED /////////////////////
            var categories = _context.Categories.Select(m=>m.Name).ToList();
            var displayOrder = 1;
           foreach(var cat in categories)
            {
                // Encode the category name for the URL
                string encodedCategoryName = System.Web.HttpUtility.UrlEncode(cat);


                links.Add(new LinkEntity
                {
                    NavigationDisplayOrder = displayOrder,
                    Name = cat,
                    Type = LinkType.navigation.ToString().ToLower(),
                    Url = $"/products?category={encodedCategoryName}"
                });
                displayOrder++;
            }
        }
        else
        {
            links = await _context.Links.Where(m=>m.NavigationId == navigation.Id).ToListAsync();
        }
        var settings = await _context.StoreSettings.FirstOrDefaultAsync();
        return new NavigationDTO
        {
            Id = navigation.Id,
            IsSticky = navigation.IsSticky,
            SiteName = settings?.SiteName ?? "EStore",
            LogoUrl = settings?.LogoURL ?? "",
            Links = links.Select(m => new LinkDTO
            {
                Id = m.Id,
                DisplayOrder = m.NavigationDisplayOrder,
                LinkType = m.Type,
                Url = m.Url,
                Name = m.Name,
            }).ToList()
        };
    }

    public async Task SeedNavigationAsync()
    {
        if (!await _context.Navigations.AnyAsync())
        {
            try
            {
                await _context.InsertAsync(new NavigationEntity());
                await AssignLinksToNavigationAsync();
            }
            catch(Exception ex)
            {
                await _logger.LogAsync(ex.ToString());
            }

        }
    }
    async Task<Response> UpdateLinkStatus(int linkId, bool active)
    {
        try
        {
            var link = await _context.Links.FirstOrDefaultAsync(m => m.Id == linkId);
            if (link == null)
            {
                response.Success = false;
                response.Error = "Link not found";
                await _logger.LogAsync(response.Error);
                return response;
            }
            if (active)
            {
                var navigationId = await _staticIds.GetNavigationIdAsync();
                link.NavigationId = navigationId;
            }
            else
            {
                link.NavigationId = 0;
            }
            await _context.UpdateAsync(link);

        }
        catch(Exception ex)
        {
            await _logger.LogAsync(ex.ToString());
            response.Success = false;
        }

        return response;
    }
    async Task AssignLinksToNavigationAsync()
    {
        var navigationTypes = new[]
       {
        LinkType.universal.ToString().ToLower(),
        LinkType.navigation.ToString().ToLower(),
       };
        var navigationId = await _staticIds.GetNavigationIdAsync();
        await _context.Links
            .Where(l => navigationTypes.Contains(l.Type))
            .Set(l => l.NavigationId, navigationId)
            .UpdateAsync();
    }

    public async Task<List<LinkDTO>> GetAllAvailableNavigationLinks()
    {
        try
        {
        var navigationTypes = new[]
            {
             LinkType.universal.ToString().ToLower(),
             LinkType.navigation.ToString().ToLower(),
             LinkType.customer_service.ToString().ToLower()
            };
        var linksThatCanBeInNavigation = await _context.Links
            .Where(l => navigationTypes.Contains(l.Type))
            .Select(m => new LinkDTO
            {
                DisplayOrder = m.NavigationDisplayOrder,
                Id = m.Id,
                LinkType = m.Type,
                Name = m.Name,
                Url = m.Url,
            }).ToListAsync();
                return linksThatCanBeInNavigation;

        }
        catch(Exception ex)
        {
            await _logger.LogAsync(ex.ToString());
            return new List<LinkDTO>();
        }
    }

    public async Task<List<LinkDTO>> GetActiveNavigationLinks()
    {
        try
        {
            var links = new List<LinkDTO>();
            var navigation = await _context.Navigations.FirstOrDefaultAsync();
            if (!navigation.IsAllCategories)
            {
                var navigationId = await _staticIds.GetNavigationIdAsync();
                
              links = await _context.Links.Where(m => m.NavigationId == navigationId).Select(m => new LinkDTO
              {
               DisplayOrder = m.NavigationDisplayOrder,
               Id = m.Id,
               LinkType = m.Type,
               Name = m.Name,
               Url = m.Url,
              }).ToListAsync();

            }
            else
            {
                var categories = _context.Categories.Select(m => m.Name).ToList();
                var displayOrder = 1;
                foreach (var cat in categories)
                {
                    // Encode the category name for the URL
                    string encodedCategoryName = System.Web.HttpUtility.UrlEncode(cat);


                    links.Add(new LinkDTO
                    {
                        DisplayOrder = displayOrder,
                        Name = cat,
                        LinkType = LinkType.navigation.ToString().ToLower(),
                        Url = $"/products?category={encodedCategoryName}"
                    });
                    displayOrder++;
                }
            }

        return links;
        }
        catch(Exception ex)
        {
            await _logger.LogAsync(ex.ToString());
            return new List<LinkDTO>();
        }

    }

    public async Task<Response> ActivateCategoriesAsLinks(bool isActive)
    {
        try
        {
            var navigation = await _context.Navigations.FirstOrDefaultAsync();

            navigation.IsAllCategories = isActive;

            await _context.UpdateAsync(navigation);
        }
        catch(Exception ex)
        {
            response.Success = false;
           await _logger.LogAsync(ex.ToString());
        }

        return response;
    }

}
