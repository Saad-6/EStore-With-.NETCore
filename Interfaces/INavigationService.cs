using EStore.DTOs;
using EStore.Models;

namespace EStore.Interfaces;

public interface INavigationService
{
    Task SeedNavigationAsync();
    Task<NavigationDTO> GetNavigation();
    Task<List<LinkDTO>> GetActiveNavigationLinks();
    Task<Response> ActivateNavigationLink(int linkId);
    Task<Response> DeActivateNavigationLink(int linkId);
    Task<List<LinkDTO>> GetAllAvailableNavigationLinks();
    Task<Response> ActivateCategoriesAsLinks(bool active);
    Task<Response> ChangeLinkDisplayOrder(int linkId, int displayOrder);
}
