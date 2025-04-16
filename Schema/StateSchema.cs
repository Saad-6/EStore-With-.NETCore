using EStore.Entities;
using FluentMigrator;

namespace EStore.Schema;

[Migration(7397053289)]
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
            .WithColumn(nameof(StateEntity.Name)).AsString(100).NotNullable()
            .WithColumn(nameof(StateEntity.DeliveryFeeAdjustment)).AsDouble().Nullable();
    }
}
