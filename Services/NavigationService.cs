using Azure;
using EStore.Data;
using EStore.DTOs;
using EStore.Entities;
using EStore.Interfaces;
using EStore.Models;
using LinqToDB;
using Response = EStore.Models.Response;

namespace EStore.Services;

public class NavigationService : INavigationService
{
    private readonly AltDataContext _context;
    private readonly ILogRepository _logger;
    private int _navigationId;
    Response response;

    public NavigationService(AltDataContext context, ILogRepository logger, IStaticIdsService staticIds)
    {
        _context = context;
        _logger = logger;
        _navigationId = staticIds.NavigationId;
    }

    public async Task<Response> ActivateNavigationLink(int linkId)
    {
        return await UpdateLinkStatus(linkId, active: true);
    }

    public async Task<Response> ChangeLinkDisplayOrder(int linkId, int displayOrder)
    {
        try
        {

        var link = await _context.Links.FirstOrDefaultAsync(m => m.Id == linkId);
        link.DisplayOrder = displayOrder;
        await _context.UpdateAsync(link);
        }
        catch(Exception ex)
        {
            await _logger.LogAsync(ex.Message);
            response.Success = false;
        }
        return response;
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
                    DisplayOrder = displayOrder,
                    Name = cat,
                    Type = LinkType.navigation.ToString().ToLower(),
                    Url = $"/products?category={encodedCategoryName}"
                });
                displayOrder++;
            }
        }
        else
        {

        links = await _context.Links.Where(m=>m.NavigationId == _navigationId).ToListAsync();
        }
        return new NavigationDTO
        {
            Id = navigation.Id,
            IsSticky = navigation.IsSticky,
            Links = links.Select(m => new LinkDTO
            {
                Id = m.Id,
                DisplayOrder = m.DisplayOrder,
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
                await _logger.LogAsync(ex.Message);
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

            link.NavigationId = _navigationId;
        }
        else
        {
            link.NavigationId = 0;
        }
        await _context.UpdateAsync(link);

        }
        catch(Exception ex)
        {
            await _logger.LogAsync(ex.Message);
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

        var linksToUpdate = await _context.Links
            .Where(l => navigationTypes.Contains(l.Type))
            .ToListAsync();

        foreach (var link in linksToUpdate)
        {
            link.NavigationId = _navigationId;
            await _context.UpdateAsync(link);
        }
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
                DisplayOrder = m.DisplayOrder,
                Id = m.Id,
                LinkType = m.Type,
                Name = m.Name,
                Url = m.Url,
            }).ToListAsync();
                return linksThatCanBeInNavigation;

        }
        catch(Exception ex)
        {
            await _logger.LogAsync(ex.Message);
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
              links = await _context.Links.Where(m => m.NavigationId == _navigationId).Select(m => new LinkDTO
              {
               DisplayOrder = m.DisplayOrder,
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
            await _logger.LogAsync(ex.Message);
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
           await _logger.LogAsync(ex.Message);
        }

        return response;
    }

}
