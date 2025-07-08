using EStore.Entities;

namespace EStore.DTOs;

public class PageCardDTO
{
    public int? Id { get; set; }

    public string Title { get; set; }
    public string? AuthorName { get; set; }
    public string? Excerpt { get; set; }
    public string? CoverImageUrl { get; set; }
    
    public bool IsPublished {get; set;}
    public DateTime? CreatedAt { get; set; }
    public string? Slug { get; set; }
    public PageCardDTO(){}

    public PageCardDTO(PageEntity m)
    {
        Id = m.Id;
        Slug = m.Slug;
        CoverImageUrl = m.CoverImageUrl;
        Title = m.Title;
        AuthorName = m.AuthorName;
        CreatedAt = m.UpdatedAt;
        Excerpt = m.Excerpt;
        IsPublished = m.IsPublished;
    }
    
}
