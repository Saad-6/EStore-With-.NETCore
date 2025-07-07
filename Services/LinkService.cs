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
    private readonly IAltDataContext _context;
    private readonly ILogRepository _logger;
    Response response = new Response();

    public LinkService(IAltDataContext context, ILogRepository log)
    {
        _context = context;
        _logger = log;
    }
    public async Task<Response> ChangeLinkDisplayOrderAsync(int linkId, int displayOrder, LinkType linkType = LinkType.navigation)
    {
        var response = new Response(); // Initialize response
    
        try
        {
            var link = await _context.Links.FirstOrDefaultAsync(m => m.Id == linkId);
        
            if (link == null)
            {
                response.Success = false;
                response.Error = "Link not found";
                return response;
            }
        
            if (displayOrder <= 0)
            {
                response.Success = false;
                response.Error = "Display order must be greater than 0";
                return response;
            }
        
            if (linkType == LinkType.navigation)
            {
                link.NavigationDisplayOrder = displayOrder;
            }
            else
            {
                link.FooterDisplayOrder = displayOrder;
            }
        
            await _context.UpdateAsync(link);
        
            response.Success = true;
            response.Error = "Link display order updated successfully";
        }
        catch (Exception ex)
        {
            await _logger.LogAsync(ex.Message);
            response.Success = false;
            response.Error = "An error occurred while updating the link display order";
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
                new LinkEntity{IsActive = true, NavigationDisplayOrder = 1,  FooterDisplayOrder = 12, Type = nameof(LinkType.universal).ToLower(),  Name = "Home",Url = "/"},
                new LinkEntity{IsActive = true, NavigationDisplayOrder = 2,  FooterDisplayOrder = 11, Type = nameof(LinkType.universal).ToLower(),  Name = "About",Url = "/about"},
                new LinkEntity{IsActive = true, NavigationDisplayOrder = 3,  FooterDisplayOrder = 10, Type = nameof(LinkType.universal).ToLower(),  Name = "Products",Url = "/products"},
                new LinkEntity{IsActive = true, NavigationDisplayOrder = 4,  FooterDisplayOrder = 9, Type = nameof(LinkType.universal).ToLower(),  Name = "Categories",Url = "/categories"},
                new LinkEntity{IsActive = true, NavigationDisplayOrder = 5,  FooterDisplayOrder = 8, Type = nameof(LinkType.universal).ToLower(),  Name = "Deals",Url = "/deals"},
                new LinkEntity{IsActive = true, NavigationDisplayOrder = 6,  FooterDisplayOrder = 7, Type = nameof(LinkType.customer_service).ToLower(),  Name = "Profile",Url = "/profile"},
                new LinkEntity{IsActive = true, NavigationDisplayOrder = 7,  FooterDisplayOrder = 6, Type = nameof(LinkType.customer_service).ToLower(),  Name = "Contact",Url = "/contact"},
                new LinkEntity{IsActive = true, NavigationDisplayOrder = 8,  FooterDisplayOrder = 5, Type = nameof(LinkType.customer_service).ToLower(),  Name = "Frequently Asked Questions",Url = "/faq"},
                new LinkEntity{IsActive = true, NavigationDisplayOrder = 9,  FooterDisplayOrder = 4, Type = nameof(LinkType.navigation).ToLower(),  Name = "Cart",Url = "/cart"},
                new LinkEntity{IsActive = false, NavigationDisplayOrder = 10, FooterDisplayOrder = 3,  Type = nameof(LinkType.universal).ToLower(),  Name = "Blog",Url = "/news"},
                new LinkEntity{IsActive = false, NavigationDisplayOrder = 11, FooterDisplayOrder = 2,  Type = nameof(LinkType.quick_access).ToLower(),  Name = "Terms & Conditions",Url = "/termsandconditions"},
                new LinkEntity{IsActive = true, NavigationDisplayOrder = 12, FooterDisplayOrder = 1,  Type = nameof(LinkType.admin).ToLower(),  Name = "Maintenance Page",Url = "/maintenance"},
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
