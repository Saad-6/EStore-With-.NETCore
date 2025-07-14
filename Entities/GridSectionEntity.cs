using EStore.Models;
using LinqToDB.Mapping;

namespace EStore.Entities;

// Grid Section - Contains the actual grid configuration and references
[Table(Name = "GridSectionEntity")]
public class GridSectionEntity : SectionEntity
{
    [PrimaryKey, Identity]
    [Column(Name = "Id")]
    public new int Id { get; set; }
    
    [Column(Name = "GridTitle"), Nullable]
    public string? GridTitle { get; set; }

    [Column(Name = "GridType"), NotNull]
    public GridType GridType { get; set; } // Featured, Latest, Category, etc.

    [Column(Name = "MaxItems"), NotNull]
    public int MaxItems { get; set; } = 6;

    [Column(Name = "FilterCriteria"), Nullable]
    public string? FilterCriteria { get; set; } // JSON for complex filters

    [Column(Name = "ShowPagination"), NotNull]
    public bool ShowPagination { get; set; } = false;
}