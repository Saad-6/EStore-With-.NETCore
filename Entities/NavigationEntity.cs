using EStore.Models;
using LinqToDB.Mapping;

namespace EStore.Entities;

[Table(Name = nameof(NavigationEntity))]
public class NavigationEntity : BaseEntity
{
    [PrimaryKey, Identity]
    public new int Id { get; set; }

    [Column(Name = "IsSticky", CanBeNull = true)]
    public bool IsSticky { get; set; }

    [Column(Name = "IsAllCategories", CanBeNull = false)]
    public bool IsAllCategories { get; set; }
}
