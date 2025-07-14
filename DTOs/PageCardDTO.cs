using EStore.Entities;

namespace EStore.DTOs;

public class PageCardDTO
{
    public int? Id { get; set; }

    public string? Title { get; set; }
    public string? AuthorName { get; set; }
    public string? Excerpt { get; set; }
    public string? Slug { get; set; }
    public string? CoverImageUrl { get; set; }
    
    public bool IsPublished {get; set;}
    public DateTime? CreatedAt { get; set; }
    public PageCardDTO(){}

    public PageCardDTO(BlogSectionEntity m, string? slug = null, int? pageId = null)
    {
        Id = pageId ?? m.Id; // Use pageId if provided, otherwise fall back to BlogSection Id
        CoverImageUrl = m.CoverImageUrl;
        Title = m.Title;
        AuthorName = m.AuthorName;
        CreatedAt = m.PublishedDate;
        Excerpt = m.Excerpt;
        IsPublished = m.IsVisible;
        if (slug != null)
        {
            Slug = slug;
        }
    }
    
}
