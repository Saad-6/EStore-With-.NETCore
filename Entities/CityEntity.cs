
using EStore.Models;
using LinqToDB.Mapping;

namespace EStore.Entities;

[Table(Name = "CityEntity")]
public class CityEntity : BaseEntity
{
    [PrimaryKey, Identity]
    public new int Id { get; set; }

    [Column(Name = "Name", CanBeNull = false)]
    public string Name { get; set; }

    [Column(Name = "StateId", CanBeNull = false)]

    [Column(Name = "DeliveryFeeAdjustment", CanBeNull = true)]
    public double? DeliveryFeeAdjustment { get; set; }
    public int StateId { get; set; }

    [Association(ThisKey = "Id", OtherKey = "CityId")]
    public List<RegionEntity>? Regions { get; set; }
}
