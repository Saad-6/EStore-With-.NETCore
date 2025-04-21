using EStore.Entities;
using FluentMigrator;

namespace EStore.Schema;

[Migration(2763067239)]
public class RegionSchema : Migration
{
    public override void Down()
    {
        Delete.Table(nameof(RegionEntity));
    }

    public override void Up()
    {
        Create.Table(nameof(RegionEntity))
    .WithColumn(nameof(RegionEntity.Id)).AsInt32().PrimaryKey().Identity()
    .WithColumn(nameof(RegionEntity.Name)).AsString(100).NotNullable()
    .WithColumn(nameof(RegionEntity.CityId)).AsInt32().NotNullable();

    }
}
