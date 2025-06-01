using EStore.Models;
using LinqToDB.Mapping;

namespace EStore.Entities;


[Table(Name = nameof(StripeEntity))]
public class StripeEntity : BaseEntity
{
    [PrimaryKey, Identity]
    public new int Id { get; set; }

    [Column(Name = "SecretKey", CanBeNull = false)]
    public string SecretKey { get; set; }

    [Column(Name = "PublicKey", CanBeNull = false)]
    public string PublicKey { get; set; }

    [Column(Name = "TotalPayments", CanBeNull = true)]
    public int TotalPayments { get; set; } = 0;
    
public StripeEntity(string secretKey, string publicKey)
{
    SecretKey = secretKey;
    PublicKey = publicKey;
}
}
