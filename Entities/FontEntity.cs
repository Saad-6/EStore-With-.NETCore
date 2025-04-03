using LinqToDB.Mapping;

namespace EStore.Entities;

[Table(Name = nameof(FontEntity))]
public class FontEntity
{
    [PrimaryKey, Identity]
    public int Id { get; set; }

    [Column(Name = "Family", CanBeNull = true)]
    public string Family { get; set; }

    [Column(Name = "Category", CanBeNull = true)]
    public string Category { get; set; }

    [Column(Name = "Variants", CanBeNull = true)]
    public string Variants { get; set; } // Stored as JSON string of available weights/styles

    [Column(Name = "Subsets", CanBeNull = true)]
    public string Subsets { get; set; } // Stored as JSON string of available language subsets

    [Column(Name = "Files", CanBeNull = true)]
    public string Files { get; set; } // Stored as JSON string of font file URLs

    [Column(Name = "IsActive", CanBeNull = true)]
    public bool IsActive { get; set; }

    [Column(Name = "LastUpdated", CanBeNull = true)]
    public DateTime LastUpdated { get; set; }
}
