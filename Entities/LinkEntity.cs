using LinqToDB.Mapping;

namespace EStore.Entities;

[Table(Name = nameof(LinkEntity))]
public class LinkEntity
{
    [PrimaryKey, Identity]
    public int Id { get; set; }

    [Column(Name = "Name")]
    public string Name { get; set; }

    [Column(Name = "Type", CanBeNull = true)]
    public string Type { get; set; }

    [Column(Name = "Url", CanBeNull = true)]
    public string Url { get; set; }

    [Column(Name = "FooterId", CanBeNull = true)]
    public int FooterId { get; set; }

    [Column(Name = "NavigationId", CanBeNull = true)]
    public int NavigationId { get; set; }

    [Column(Name = "NavigationDisplayOrder", CanBeNull = true)]
    public int NavigationDisplayOrder { get; set; }
    
    [Column(Name = "FooterDisplayOrder", CanBeNull = true)]
    public int FooterDisplayOrder { get; set; }
    
    [Column(Name = "IsActive")]
    public bool IsActive { get; set; }
}
