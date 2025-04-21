using EStore.Entities;
using FluentMigrator;

namespace EStore.Schema;

[Migration(735322529)]
public class StateSchema : Migration
{
    public override void Down()
    {
        Delete.Table(nameof(StateEntity));
    }

    public override void Up()
    {
        Create.Table(nameof(StateEntity))
            .WithColumn(nameof(StateEntity.Id)).AsInt32().PrimaryKey().Identity()
            .WithColumn(nameof(StateEntity.DeliveryEntityId)).AsInt32().NotNullable()
            .WithColumn(nameof(StateEntity.Name)).AsString(100).NotNullable()
            .WithColumn(nameof(StateEntity.DeliveryFeeAdjustment)).AsDouble().Nullable();
    }
}
