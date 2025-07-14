using EStore.Models;
using LinqToDB.Mapping;

namespace EStore.Entities;

// Base Section Entity
[Table(Name = "SectionEntity")]
public abstract class SectionEntity : BaseEntity
{
    [PrimaryKey, Identity]
    [Column(Name = "Id")]
    public new int Id { get; set; }

    [Column(Name = "PageId"), NotNull]
    public int PageId { get; set; }

    [Column(Name = "SectionType"), NotNull]
    public SectionType SectionType { get; set; }

    [Column(Name = "DisplayOrder"), NotNull]
    public int DisplayOrder { get; set; }

    [Column(Name = "IsVisible"), NotNull]
    public bool IsVisible { get; set; } = true;

    [Column(Name = "CssClasses"), Nullable]
    public string? CssClasses { get; set; }

    [Column(Name = "CustomSettings"), Nullable]
    public string? CustomSettings { get; set; } // JSON for additional config
}