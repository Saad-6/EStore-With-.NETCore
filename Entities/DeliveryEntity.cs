using EStore.Models;
using LinqToDB.Mapping;

namespace EStore.Entities;

[Table(Name = "DeliveryEntity")]
public class DeliveryEntity : BaseEntity
{
    [PrimaryKey, Identity]
    public new int Id { get; set; }
    
    [Column(Name = "StandardDeliveryFee"), Nullable] 
    public decimal StandardDeliveryFee { get; set; }
    
    [Column(Name = "StandardDeliveryTime"), Nullable] 
    public int StandardDeliveryTime { get; set; }
}
