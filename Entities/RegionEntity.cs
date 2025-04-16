using EStore.Models;
using LinqToDB.Mapping;

namespace EStore.Entities;

[Table(Name = "RegionEntity")]
public class RegionEntity : BaseEntity
{
    [PrimaryKey, Identity]
    public new int Id { get; set; }

    [Column(Name = "Name", CanBeNull = false)]
    public string Name { get; set; }

    [Column(Name = "CityId", CanBeNull = false)]
    public int CityId { get; set; }
}
