using EStore.Data;
using EStore.DTOs;
using EStore.Entities;
using EStore.Interfaces;
using EStore.Models;
using LinqToDB;
using LinqToDB.Data;


namespace EStore.Services;

public class FooterService : IFooterService
{
    private readonly IAltDataContext _context;
    private readonly ILinkService _linkService;
    private readonly ILogRepository _logger;
    private readonly IStaticIdsService _staticIds;
    private readonly IAppSettingsService _appSettings;
    Response response = new Response();
    public FooterService(IAltDataContext context,
        ILinkService linkService,
        ILogRepository logger,
        IStaticIdsService staticIds,
        IAppSettingsService appSettings)
    {
        _context = context;
        _linkService = linkService;
        _logger = logger;
        _staticIds = staticIds;
        _appSettings = appSettings;
    }

    public async Task<Response> ActivateFooterLink(int linkId)
    {
     return await UpdateLinkStatus(linkId, active: true);
    }

    public async Task<Response> ActivateIcon(int iconId)
    {
        return await UpdateIconStatus(iconId, active: true);
    }

    public async Task<Response> ChangeIconLink(int iconId, string url)
    {
        var icon =  await _context.Icons.FirstOrDefaultAsync(x => x.Id == iconId);
        if(icon == null)
        {
            response.Success  = false;
            response.Error = "Icon not found";
            return response;
        }
        icon.LinkUrl = url;
        await _context.UpdateAsync(icon);
        return response;
    }

    public Task<Response> ChangeLinkDisplayOrder(int linkId, int displayOrder)
    {
        throw new NotImplementedException();
    }

    public async Task<Response> DeActivateFooterLink(int linkId)
    {
        return await UpdateLinkStatus(linkId, active: false);
    }

    public async Task<Response> DeActivateIcon(int iconId)
    {
        return await UpdateIconStatus(iconId, active: false);
    }
    
    async Task SeedIconsAsync()
    {
        if(!await _context.Icons.AnyAsync())
        {
            try
            { 
                var footerId = await _staticIds.GetFooterIdAsync();
                var icons = new List<IconEntity>()
                {
         
                new IconEntity {FooterId = footerId, LinkUrl = "#" ,Platform = "Facebook", IsActive = false, DisplayOrder = 1},
                new IconEntity {FooterId = footerId, LinkUrl = "#" ,Platform = "X", IsActive = false, DisplayOrder = 2},
                new IconEntity {FooterId = footerId, LinkUrl = "#" ,Platform = "Instagram", IsActive = false, DisplayOrder = 3},
                new IconEntity {FooterId = footerId, LinkUrl = "#" ,Platform = "LinkedIn", IsActive = false, DisplayOrder = 4},
                new IconEntity {FooterId = footerId, LinkUrl = "#" ,Platform = "Whatsapp", IsActive = false, DisplayOrder = 5},

                };
              
                await _context.BulkCopyAsync(icons);
            }
            catch(Exception ex)
            {
               await  _logger.LogAsync(ex.Message);
            }

        }

    }

    async Task AssignLinksToFooterAsync()
    {
        var footerTypes = new[]
       {
        nameof(LinkType.universal).ToLower(),
        nameof(LinkType.customer_service).ToLower(),
        nameof(LinkType.quick_access).ToLower()
       };
        var footerId = await _staticIds.GetFooterIdAsync();
        var count = await _context.Links
            .Where(l => footerTypes.Contains(l.Type))
            .CountAsync();
        var sql = _context.Links
            .Where(l => footerTypes.Contains(l.Type))
            .Set(l => l.FooterId, footerId).ToString();
         await _context.Links
            .Where(l => footerTypes.Contains(l.Type))
            .Set(l => l.FooterId, footerId)
            .UpdateAsync();
    }

    public async Task<List<LinkDTO>> GetActiveFooterLinks()
    {
        var footerId = await _staticIds.GetFooterIdAsync();
        var links = await _context.Links.Where(m=>m.FooterId == footerId).Select(m=> new LinkDTO
        {
            DisplayOrder = m.FooterDisplayOrder,
            Id = m.Id,
            LinkType = m.Type,
            Name = m.Name,
            Url = m.Url,
        }).ToListAsync();

        return links;
    }

    public async Task<List<LinkDTO>> GetAllAvailableFooterLinks()
    {
        var footerTypes = new[]
       {
        nameof(LinkType.universal).ToLower(),
        nameof(LinkType.customer_service).ToLower(),
        nameof(LinkType.quick_access).ToLower()
       };

        var linksThatCanBeInFooter = await _context.Links
            .Where(l => footerTypes.Contains(l.Type))
            .Select(m => new LinkDTO
            {
                DisplayOrder = m.FooterDisplayOrder,
                Id = m.Id,
                LinkType = m.Type,
                Name = m.Name,
                Url = m.Url,
            }).ToListAsync();
        return linksThatCanBeInFooter;
    }

    public async Task<Response> UpdateAboutUs(string aboutUs)
    {
        var footer = await _context.Footers.FirstOrDefaultAsync();
        if (footer == null)
        {
            response.Error = "Footer not found";
            response.Success = false;
            return response;
        }
        footer.AboutUsText = aboutUs;
        await _context.UpdateAsync(footer);
        return response;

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
                var footerId = await _staticIds.GetFooterIdAsync();
                link.FooterId = footerId;
            }
            else
            {
                link.FooterId = 0;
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
    async Task<Response> UpdateIconStatus(int iconId, bool active)
    {
        var icon = await _context.Icons.FirstOrDefaultAsync(i => i.Id == iconId);
        if (icon == null)
        {
            response.Success = false;
            response.Error = "Icon not found";
            return response;
        }
        if (active)
        {
            icon.IsActive = true;
        }
        else
        {
            icon.IsActive = false;
        }
        await _context.UpdateAsync(icon);
        return response;
    }

    public async Task SeedFooterAsync()
    {
        if (!await _context.Footers.AnyAsync())  
        {
            try
            {
                await _context.InsertAsync(new FooterEntity());
                await SeedIconsAsync();
                await AssignLinksToFooterAsync();
            }
            catch(Exception ex)
            {
                await _logger.LogAsync(ex.Message);
            }

        }

    }

    public async Task<List<IconEntity>> GetAllIcons()
    {
       return await _context.Icons.ToListAsync();
    }

    public async Task<List<IconEntity>> GetActiveIcons()
    {
        return await _context.Icons.Where(m=>m.IsActive == true).ToListAsync();
    }

    public async Task<string> GetAboutUs()
    {
        var aboutUs = (await _context.Footers.FirstOrDefaultAsync())?.AboutUsText ?? "Footer Not Found";
        return aboutUs;
    }

    public async Task<FooterDTO> GetFooter()
    {
        try
        {
            var footer = await _context.Footers.FirstOrDefaultAsync();
            var settings = await _appSettings.GetGeneralSettingsAsync();
            var footerTypes = new[]
             {
             LinkType.universal.ToString().ToLower(),
             LinkType.quick_access.ToString().ToLower()
             };
            var footerLinks = await GetActiveFooterLinks();

            var customerLinks = footerLinks.Where(m => m.LinkType == LinkType.customer_service.ToString().ToLower()).ToList();
            var quickLinks = footerLinks.Where(m => footerTypes.Contains(m.LinkType)).ToList();
            var icons = await GetActiveIcons();

            return new FooterDTO
            {
                CustomerServiceLinks = customerLinks,
                AboutUs = footer.AboutUsText,
                QuickLinks = quickLinks,
                Icons = icons,
                StoreName = settings.SiteName
            };
        }
        catch(Exception ex)
        {
            await _logger.LogAsync(ex.Message);
            return new FooterDTO();
        }

 
    }
}
