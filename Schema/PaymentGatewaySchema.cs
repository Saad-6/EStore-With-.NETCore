using EStore.Entities;
using FluentMigrator;

namespace EStore.Schema;
[Migration(2805148520)]
public class PaymentGatewaySchema : Migration
{
    public override void Up()
    {
        Create.Table(nameof(PaymentGatewayEntity))
            .WithColumn(nameof(PaymentGatewayEntity.Id)).AsInt32().PrimaryKey().Identity()
            .WithColumn(nameof(PaymentGatewayEntity.Name)).AsString(100).NotNullable()
            .WithColumn(nameof(PaymentGatewayEntity.IsActive)).AsBoolean().NotNullable().WithDefaultValue(false)
            .WithColumn(nameof(PaymentGatewayEntity.SecretKey)).AsString(300).NotNullable()
            .WithColumn(nameof(PaymentGatewayEntity.PublicKey)).AsString(300).Nullable()
            .WithColumn(nameof(PaymentGatewayEntity.TotalPayments)).AsInt32().NotNullable().WithDefaultValue(0)
            .WithColumn(nameof(PaymentGatewayEntity.WebhookSecret)).AsString(300).Nullable()
            .WithColumn(nameof(PaymentGatewayEntity.AdditionalData)).AsString(int.MaxValue).Nullable()
            .WithColumn(nameof(PaymentGatewayEntity.CreatedAt)).AsDateTime().NotNullable()
            .WithColumn(nameof(PaymentGatewayEntity.UpdatedAt)).AsDateTime().Nullable();
        Execute.Sql($@"
                CREATE UNIQUE INDEX ""UX_OnlyOneActiveGateway""
                ON ""{nameof(PaymentGatewayEntity)}"" (""{nameof(PaymentGatewayEntity.IsActive)}"")
                WHERE ""{nameof(PaymentGatewayEntity.IsActive)}"" = TRUE;
                ");
        //    Execute.Sql(@"
        //    CREATE UNIQUE INDEX UX_OnlyOneActiveGateway
        //    ON PaymentGatewayEntity (IsActive)
        //    WHERE IsActive = 1
        //");

    }

    public override void Down()
    {
        Delete.Table(nameof(PaymentGatewayEntity));
    }
}