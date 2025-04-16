using EStore.Models;
using LinqToDB.Mapping;

namespace EStore.Entities;

[Table(Name = "StateEntity")]
public class StateEntity : BaseEntity
{
    [PrimaryKey, Identity]
    public new int Id { get; set; }

    [Column(Name = "DeliveryEntityId", CanBeNull = false)]
    public int DeliveryEntityId { get; set; }

    [Column(Name = "Name")]
    public string Name { get; set; }

    [Column(Name = "DeliveryFeeAdjustment", CanBeNull = true)]
    public double? DeliveryFeeAdjustment { get; set; }

    [Association(ThisKey = "Id", OtherKey = "StateId")]
    public List<CityEntity>? Cities { get; set; }

}
