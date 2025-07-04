using EStore.Entities;
using FluentMigrator;

namespace EStore.Schema;


[Migration(765296405)]
public class DeliverySettingsSchema : Migration
{
    public override void Down()
    {
        Delete.Table(nameof(DeliveryEntity));
    }

    public override void Up()
    {
        Create.Table(nameof(DeliveryEntity))
            .WithColumn(nameof(DeliveryEntity.Id)).AsInt32().PrimaryKey().Identity()
            .WithColumn(nameof(DeliveryEntity.StandardDeliveryFee)).AsDecimal().Nullable()
            .WithColumn(nameof(DeliveryEntity.StandardDeliveryTime)).AsInt32().Nullable()
            ;
    }
}
