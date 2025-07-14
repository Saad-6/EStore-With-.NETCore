using EStore.Models;
using LinqToDB.Mapping;

namespace EStore.Entities;

[Table(Name = "PageEntity")]
public class PageEntity : BaseEntity
{
    [PrimaryKey, Identity]
    [Column(Name = "Id")]
    public new int Id { get; set; }
    
    [Column(Name = "Slug"), NotNull]
    public string Slug { get; set; }
    
    [Column(Name = "IsPublished"), NotNull]
    public bool IsPublished { get; set; } = false;
    
    [Column(Name = "PageType"), NotNull]
    public PageType PageType { get; set; } = PageType.BlogPost;
    
    [Column(Name = "SEOId"), Nullable]
    public int? SEOId { get; set; }
}