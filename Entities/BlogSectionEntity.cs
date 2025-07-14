using LinqToDB.Mapping;

namespace EStore.Entities;

//Blog Section - Contains the actual blog content directly
[Table(Name = "BlogSectionEntity")]
public class BlogSectionEntity : SectionEntity
{
    [PrimaryKey, Identity]
    [Column(Name = "Id")]
    public new int Id { get; set; }
    [Column(Name = "Title"), NotNull]
    public string? Title { get; set; }
    
    [Column(Name = "Excerpt"), Nullable]
    public string? Excerpt { get; set; }

    [Column(Name = "Content"), Nullable]
    public string? Content { get; set; } // The actual HTML content

    [Column(Name = "CoverImageUrl"), Nullable]
    public string? CoverImageUrl { get; set; }
    
    [Column(Name = "AuthorName"), Nullable]
    public string? AuthorName { get; set; }

    [Column(Name = "PublishedDate"), Nullable]
    public DateTime? PublishedDate { get; set; }

    [Column(Name = "Tags"), Nullable]
    public string? Tags { get; set; } // Comma-separated

    [Column(Name = "ShowAuthor"), NotNull]
    public bool ShowAuthor { get; set; } = true;

    [Column(Name = "ShowDate"), NotNull]
    public bool ShowDate { get; set; } = true;

    [Column(Name = "ShowTags"), NotNull]
    public bool ShowTags { get; set; } = true;
}