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

    Task<Response> ReorderSectionsV2Async(int pageId, List<SectionOrderDTO> sections);
    Task<Response> UpdatePageAsync(PageUpdateDTO dto, List<IFormFile> files = null);
    Task<PageDetailDTO> GetPageDetailsBySlugAsync(string slug, PageType pageType = PageType.BlogPost);
    Task<Response> CreatePageAsync(PageCreateDTO pageDetail);
    Task<Response> UpdatePageAsync(PageCreateDTO pageDetail);
    Task<Response> DeletePageAsync(int id);
    Task<bool> SlugExistsAsync(string slug, PageType type, int? excludeId = null);
    Task<Response> SetPublishedStatusAsync(int id, bool status);
    Task<Response> AddSectionAsync(int pageId, SectionCreateDTO section);
    Task<Response> UpdateSectionAsync(int sectionId, SectionCreateDTO section);
    Task<Response> DeleteSectionAsync(int sectionId);
    Task<Response> ReorderSectionsAsync(int pageId, List<int> orderedSectionIds);
    Task SeedDefaultPagesAsync();

}