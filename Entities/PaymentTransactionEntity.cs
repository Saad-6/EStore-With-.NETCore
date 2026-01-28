using EStore.Models;
using LinqToDB.Mapping;

namespace EStore.Entities;

[Table(Name = nameof(PaymentTransactionEntity))]
public class PaymentTransactionEntity : BaseEntity
{
    [PrimaryKey, Identity]
    public new int Id { get; set; }

    [Column(Name = "OrderId", CanBeNull = false)]
    public string OrderId { get; set; }

    [Column(Name = "PaymentIntentId", CanBeNull = false)]
    public string PaymentIntentId { get; set; }

    [Column(Name = "PaymentMethod", CanBeNull = false)]
    public string PaymentMethod { get; set; }

    [Column(Name = "Amount", CanBeNull = false)]
    public decimal Amount { get; set; }

    [Column(Name = "Currency", CanBeNull = false)]
    public string Currency { get; set; }

    [Column(Name = "Status", CanBeNull = false)]
    public string Status { get; set; } // pending, succeeded, failed, refunded

    [Column(Name = "ClientSecret", CanBeNull = true)]
    public string? ClientSecret { get; set; }

    [Column(Name = "CreatedAt", CanBeNull = false)]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column(Name = "UpdatedAt", CanBeNull = false)]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [Column(Name = "FailureReason", CanBeNull = true)]
    public string? FailureReason { get; set; }

    [Column(Name = "IdempotencyKey", CanBeNull = false)]
    public string IdempotencyKey { get; set; }

    public PaymentTransactionEntity() { }
}
