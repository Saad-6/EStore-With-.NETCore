using EStore.DTOs;
using EStore.Models;

namespace EStore.Interfaces;

public interface ILinkService
{
    Task SeedLinksAsync();
    Task<Response> ChangeLinkDisplayOrderAsync(int linkId, int displayOrder, LinkType linkType = LinkType.navigation);
}
