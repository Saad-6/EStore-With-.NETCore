using EStore.Models;
using LinqToDB.Mapping;

namespace EStore.Entities;

[Table(Name = "OTPEntity")]
public class OTPEntity : BaseEntity
{
    [PrimaryKey, Identity]
    public new int Id { get; set; }

    [Column(Name = "Code", CanBeNull = false)]
    public string Code { get; set; }  

    [Column(Name = "Email", CanBeNull = false)]
    public string Email { get; set; }

    [Column(Name = "CreatedAt", CanBeNull = false)]
    public DateTime CreatedAt { get; set; }

}
