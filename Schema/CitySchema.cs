using EStore.Entities;
using FluentMigrator;

namespace EStore.Schema;

[Migration(73972759235)]
public class CitySchema : Migration
{
    public override void Down()
    {
        Delete.Table(nameof(CityEntity));
    }

    public override void Up()
    {
        Create.Table(nameof(CityEntity))
    .WithColumn(nameof(CityEntity.Id)).AsInt32().PrimaryKey().Identity()
    .WithColumn(nameof(CityEntity.Name)).AsString(100).NotNullable()
    .WithColumn(nameof(CityEntity.StateId)).AsInt32().NotNullable()
    .WithColumn(nameof(CityEntity.DeliveryFeeAdjustment)).AsDouble().Nullable();
    }
}
