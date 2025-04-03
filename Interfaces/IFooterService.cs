using EStore.DTOs;
using EStore.Entities;
using EStore.Models;

namespace EStore.Interfaces;

public interface IFooterService
{
    Task SeedFooterAsync();
    Task<string> GetAboutUs();
    Task<FooterDTO> GetFooter();
    Task<List<IconEntity>> GetAllIcons();
    Task<List<IconEntity>> GetActiveIcons();
    Task<Response> ActivateIcon(int iconId);
    Task<Response> DeActivateIcon(int iconId);
    Task<List<LinkDTO>> GetActiveFooterLinks();
    Task<Response> UpdateAboutUs(string aboutUs);
    Task<Response> ActivateFooterLink(int linkId);
    Task<Response> DeActivateFooterLink(int linkId);
    Task<List<LinkDTO>> GetAllAvailableFooterLinks();
    Task<Response> ChangeIconLink(int iconId, string url);
    Task<Response> ChangeLinkDisplayOrder(int linkId, int displayOrder);

}
