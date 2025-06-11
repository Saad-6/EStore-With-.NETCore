using EStore.Models;
using LinqToDB.Mapping;

namespace EStore.Entities;


[Table(Name = nameof(PaymentGatewayEntity))]
public class PaymentGatewayEntity : BaseEntity
{
    [PrimaryKey, Identity]
    public new int Id { get; set; }

    [Column(Name = "Name", CanBeNull = false)]
    public string Name { get; set; }

    [Column(Name = "IsActive", CanBeNull = false)]
    public bool IsActive { get; set; } = false;

    [Column(Name = "SecretKey", CanBeNull = false)]
    public string SecretKey { get; set; }

    [Column(Name = "PublicKey", CanBeNull = true)]
    public string PublicKey { get; set; }

    [Column(Name = "TotalPayments", CanBeNull = true)]
    public int TotalPayments { get; set; } = 0;

    [Column(Name = "WebhookSecret", CanBeNull = true)]
    public string WebhookSecret { get; set; }

    [Column(Name = "AdditionalData", CanBeNull = true)]
    public string AdditionalData { get; set; }

    [Column(Name = "CreatedAt", CanBeNull = false)]
    public DateTime CreatedAt { get; set; }

    [Column(Name = "UpdatedAt", CanBeNull = true)]
    public DateTime UpdatedAt { get; set; }

    public PaymentGatewayEntity() { }
    public PaymentGatewayEntity(string secretKey, string publicKey)
{
    SecretKey = secretKey;
    PublicKey = publicKey;
}
}
