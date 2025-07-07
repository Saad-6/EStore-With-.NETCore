using EStore.Models;
using LinqToDB.Mapping;

namespace EStore.Entities;

[Table(Name = "PageEntity")]
public class PageEntity : BaseEntity
{
    [PrimaryKey, Identity]
    [Column(Name = "Id")]
    public new int Id { get; set; }

    [Column(Name = "Title"), NotNull]
    public string Title { get; set; }

    [Column(Name = "Slug"), NotNull]
    public string Slug { get; set; }
    // for SEO-friendly URLs like /blog/hello-world

    [Column(Name = "Content"), NotNull]
    public string Content { get; set; }
    // store rich HTML directly

    [Column(Name = "Excerpt"), Nullable]
    public string? Excerpt { get; set; }
    // short preview/summary for blog card

    [Column(Name = "CoverImageUrl"), Nullable]
    public string? CoverImageUrl { get; set; }
    // relative or full image URL

    [Column(Name = "AuthorName"), Nullable]
    public string? AuthorName { get; set; }

    [Column(Name = "Tags"), Nullable]
    public string? Tags { get; set; }
    // comma-separated list for now: "seo,marketing,design"

    [Column(Name = "IsPublished"), NotNull]
    public bool IsPublished { get; set; } = false;

    [Column(Name = "PublishedAt"), Nullable]
    public DateTime? PublishedAt { get; set; } = DateTime.UtcNow;
    
    [Column(Name = "UpdatedAt"), Nullable]
    public DateTime? UpdatedAt { get; set; } = DateTime.UtcNow;
    
    [Column(Name = "PageType"), NotNull]
    public PageType PageType { get; set; } = PageType.BlogPost;
    
    [Column(Name = "SEOId"), Nullable]
    public int? SEOId { get; set; }
}