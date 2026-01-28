using EStore.Entities;
using FluentMigrator;

namespace EStore.Schema;

[Migration(2026012701)]
public class PaymentTransactionSchema : Migration
{
    public override void Up()
    {
        Create.Table(nameof(PaymentTransactionEntity))
            .WithColumn(nameof(PaymentTransactionEntity.Id)).AsInt32().PrimaryKey().Identity()
            .WithColumn(nameof(PaymentTransactionEntity.OrderId)).AsString(50).NotNullable()
            .WithColumn(nameof(PaymentTransactionEntity.PaymentIntentId)).AsString(200).NotNullable()
            .WithColumn(nameof(PaymentTransactionEntity.PaymentMethod)).AsString(50).NotNullable()
            .WithColumn(nameof(PaymentTransactionEntity.Amount)).AsDecimal(18, 2).NotNullable()
            .WithColumn(nameof(PaymentTransactionEntity.Currency)).AsString(10).NotNullable()
            .WithColumn(nameof(PaymentTransactionEntity.Status)).AsString(50).NotNullable()
            .WithColumn(nameof(PaymentTransactionEntity.ClientSecret)).AsString(500).Nullable()
            .WithColumn(nameof(PaymentTransactionEntity.CreatedAt)).AsDateTime().NotNullable()
            .WithColumn(nameof(PaymentTransactionEntity.UpdatedAt)).AsDateTime().NotNullable()
            .WithColumn(nameof(PaymentTransactionEntity.FailureReason)).AsString(int.MaxValue).Nullable()
            .WithColumn(nameof(PaymentTransactionEntity.IdempotencyKey)).AsString(200).NotNullable();

        // Create indexes for performance and constraints
        Create.Index("IX_PaymentTransaction_OrderId")
            .OnTable(nameof(PaymentTransactionEntity))
            .OnColumn(nameof(PaymentTransactionEntity.OrderId));

        Create.Index("UX_PaymentTransaction_PaymentIntentId")
            .OnTable(nameof(PaymentTransactionEntity))
            .OnColumn(nameof(PaymentTransactionEntity.PaymentIntentId))
            .Unique();

        Create.Index("UX_PaymentTransaction_IdempotencyKey")
            .OnTable(nameof(PaymentTransactionEntity))
            .OnColumn(nameof(PaymentTransactionEntity.IdempotencyKey))
            .Unique();
    }

    public override void Down()
    {
        Delete.Table(nameof(PaymentTransactionEntity));
    }
}
