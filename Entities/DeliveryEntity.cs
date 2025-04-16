using EStore.Models;
using LinqToDB.Mapping;

namespace EStore.Entities;

[Table(Name = "DeliveryEntity")]
public class DeliveryEntity : BaseEntity
{
    [PrimaryKey, Identity]
    public new int Id { get; set; }
}
