using EStore.DTOs;
using EStore.Models;

namespace EStore.Interfaces;

public interface IPageService
{
    Task<List<PageCardDTO>> GetPageCardsAsync(int page = 1,
        int size = 5,
        string? searchQuery = null,
        bool latestFirst  = true,
        PageType pageType = PageType.BlogPost);
    Task<PageDetailDTO> GetPageDetailsByIdAsync(int id);
    Task<PageDetailDTO> GetPageDetailsBySlugAsync(string slug, PageType pageType = PageType.BlogPost);
    Task<Response> CreatePageAsync(PageDetailDTO pageDetail );
    Task<Response> UpdatePageAsync(PageDetailDTO pageDetail );
    Task<Response> DeletePageAsync(int id);
    Task<bool> SlugExistsAsync(string slug, PageType type, int? excludeId = null);
    Task<Response> SetPublishedStatusAsync(int id, bool status);
    Task SeedDefaultPagesAsync();

}