using LinqToDB.Mapping;

namespace EStore.Entities;

[Table(Name = nameof(IconEntity))]
public class IconEntity
{
    [PrimaryKey, Identity]
    public int Id { get; set; }

    // This property identifies the social platform (e.g., "Facebook", "Instagram", etc.)
    [Column(Name = "Platform")]
    public string Platform { get; set; }

    // The URL the icon should link to (this could be empty if not configured)
    [Column(Name = "LinkUrl", CanBeNull = true)]
    public string LinkUrl { get; set; }

    // Flag to indicate if this icon should be shown in the footer
    [Column(Name = "IsActive")]
    public bool IsActive { get; set; }

    // Determines ordering in the footer
    [Column(Name = "DisplayOrder", CanBeNull = true)]
    public int DisplayOrder { get; set; }

    // Foreign key to the footer; if you have a one-to-many relationship (one footer has many icons)
    [Column(Name = "FooterId", CanBeNull = true)]
    public int FooterId { get; set; }
}
