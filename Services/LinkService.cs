using Azure;
using EStore.Data;
using EStore.DTOs;
using EStore.Entities;
using EStore.Interfaces;
using EStore.Models;
using LinqToDB;
using LinqToDB.Data;
using Response = EStore.Models.Response;

namespace EStore.Services;

public class LinkService : ILinkService
{
    private readonly AltDataContext _context;
    private readonly ILogRepository _logger;
    Response response = new Response();

    public LinkService(AltDataContext context, ILogRepository log)
    {
        _context = context;
        _logger = log;
    }
    public async Task<Response> ChangeLinkDisplayOrderAsync(int linkId, int displayOrder)
    {
        try
        {

            var link = await _context.Links.FirstOrDefaultAsync(m => m.Id == linkId);
            link.DisplayOrder = displayOrder;
            await _context.UpdateAsync(link);
        }
        catch (Exception ex)
        {
            await _logger.LogAsync(ex.Message);
            response.Success = false;
        }
        return response;
    }
    public async Task SeedLinksAsync()
    {
        if (!await _context.Links.AnyAsync())
        {
        try
        {
        var linksToBeSeeded = new List<LinkEntity>()
        {
        new LinkEntity{DisplayOrder = 1, Type = LinkType.universal.ToString().ToLower(),  Name = "Home",Url = "/"},
        new LinkEntity{DisplayOrder = 2, Type = LinkType.universal.ToString().ToLower(),  Name = "About",Url = "/about"},
        new LinkEntity{DisplayOrder = 3, Type = LinkType.universal.ToString().ToLower(),  Name = "Products",Url = "/products"},
        new LinkEntity{DisplayOrder = 4, Type = LinkType.universal.ToString().ToLower(),  Name = "Categories",Url = "/categories"},
        new LinkEntity{DisplayOrder = 5, Type = LinkType.universal.ToString().ToLower(),  Name = "Deals",Url = "/deals"},
        new LinkEntity{DisplayOrder = 6, Type = LinkType.customer_service.ToString().ToLower(),  Name = "Profile",Url = "/profile"},
        new LinkEntity{DisplayOrder = 7, Type = LinkType.customer_service.ToString().ToLower(),  Name = "Contact",Url = "/contact"},
        new LinkEntity{DisplayOrder = 8, Type = LinkType.customer_service.ToString().ToLower(),  Name = "Frequently Asked Questions",Url = "/faq"},
        new LinkEntity{DisplayOrder = 9, Type = LinkType.navigation.ToString().ToLower(),  Name = "Cart",Url = "/cart"},
        new LinkEntity{DisplayOrder = 10, Type = LinkType.universal.ToString().ToLower(),  Name = "Blog",Url = "/news"},
        new LinkEntity{DisplayOrder = 11, Type = LinkType.quick_access.ToString().ToLower(),  Name = "Terms & Conditions",Url = "/termsandconditions"},
        new LinkEntity{DisplayOrder = 12, Type = LinkType.admin.ToString().ToLower(),  Name = "Maintenance Page",Url = "/maintenance"},
        };

        await _context.BulkCopyAsync(linksToBeSeeded);
        }
        catch (Exception ex)
        {
            await _logger.LogAsync(ex.Message);
            return;
        }

        }
    }
}
