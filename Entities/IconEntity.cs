using LinqToDB.Mapping;

namespace EStore.Entities;

[Table(Name = nameof(IconEntity))]
public class IconEntity
{
    [PrimaryKey, Identity]
    public int Id { get; set; }
    
    [Column(Name = "Platform")]
    public string Platform { get; set; }
    
    [Column(Name = "LinkUrl", CanBeNull = true)]
    public string LinkUrl { get; set; }
    
    [Column(Name = "IsActive")]
    public bool IsActive { get; set; }
    
    [Column(Name = "DisplayOrder", CanBeNull = true)]
    public int DisplayOrder { get; set; }
    
    [Column(Name = "FooterId", CanBeNull = true)]
    public int FooterId { get; set; }
}
