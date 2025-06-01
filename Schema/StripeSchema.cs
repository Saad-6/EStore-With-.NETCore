using EStore.Entities;
using FluentMigrator;

namespace EStore.Schema;
[Migration(25395169520)]
public class StripeSchema : Migration
{
    public override void Up()
    {
        Create.Table(nameof(StripeEntity))
            .WithColumn(nameof(StripeEntity.Id)).AsInt32().PrimaryKey().Identity()
            .WithColumn(nameof(StripeEntity.PublicKey)).AsString(300).NotNullable()
            .WithColumn(nameof(StripeEntity.SecretKey)).AsString(300).NotNullable()
            .WithColumn(nameof(StripeEntity.TotalPayments)).AsInt32().Nullable();
    }

    public override void Down()
    {
        Delete.Table(nameof(StripeEntity));
    }
}