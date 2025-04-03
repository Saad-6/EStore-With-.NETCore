using EStore.Models;
using LinqToDB.Mapping;

namespace EStore.Entities;


[Table(Name = nameof(TopStripEntity))]
public class TopStripEntity : BaseEntity
{
    [PrimaryKey, Identity]
    public new int Id { get; set; }

    [Column(Name = "TextColor", CanBeNull = true)]
    public string TextColor { get; set; }

    [Column(Name = "BackgroundColor", CanBeNull = true)]
    public string BackgroundColor { get; set; }

    [Column(Name = "IsActive", CanBeNull = true)]
    public bool IsActive { get; set; }

}
