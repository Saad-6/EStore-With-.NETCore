using EStore.Models;
using LinqToDB.Mapping;

namespace EStore.Entities;

[Table(Name = "EmailConfigurationEntity")]
public class EmailConfigurationEntity : BaseEntity
{
    [PrimaryKey, Identity]
    public new int Id { get; set; }

    [Column(Name = "Server", CanBeNull = false)]
    public string Server { get; set; }

    [Column(Name = "Port", CanBeNull = false)]
    public int Port { get; set; }

    [Column(Name = "Email", CanBeNull = false)]
    public string Email { get; set; }

    [Column(Name = "Password", CanBeNull = false)]
    public string Password { get; set; }

}
