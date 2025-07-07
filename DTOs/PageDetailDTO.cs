using EcommerceAPI.Models;
using EStore.Entities;
using EStore.Models;

namespace EStore.DTOs;

public class PageDetailDTO
{
    public int? Id { get; set; }

    public string Title { get; set; }

    public string Slug { get; set; }

    public string Content { get; set; }

    public string? Excerpt { get; set; }

    public IFormFile? CoverImageFile { get; set; }
    
    public List<IFormFile>? ImagesInsideHtml { get; set; }
    public string? CoverImageUrl { get; set; }

    public string? AuthorName { get; set; }

    public string? Tags { get; set; }

    public bool IsPublished { get; set; }

    public DateTime? PublishedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public SEODTO? Seo { get; set; }
    
    public PageType PageType { get; set; } = PageType.BlogPost;
    
    public PageDetailDTO(){}

    public PageDetailDTO(PageEntity pageEntity)
    {
        Id = pageEntity.Id;
        Title = pageEntity.Title;
        Slug = pageEntity.Slug;
        Content = pageEntity.Content;
        Excerpt = pageEntity.Excerpt;
        CoverImageUrl = pageEntity.CoverImageUrl;
        AuthorName = pageEntity.AuthorName;
        Tags = pageEntity.Tags;
        IsPublished = pageEntity.IsPublished;
        PublishedAt = pageEntity.PublishedAt;
        UpdatedAt = pageEntity.UpdatedAt;
        PageType = pageEntity.PageType;
    }
}
