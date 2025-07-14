using EStore.Entities;

namespace EStore.Schema;

using FluentMigrator;

[Migration(20250709225900)]
public class GridContentEntitySchema : Migration
{
    public override void Up()
    {
        Create.Table(nameof(GridContentEntity))
            .WithColumn(nameof(GridContentEntity.Id)).AsInt32().PrimaryKey().Identity()
            .WithColumn(nameof(GridContentEntity.ProductId)).AsInt32().Nullable()
            .WithColumn(nameof(GridContentEntity.CategoryId)).AsInt32().Nullable()
            .WithColumn(nameof(GridContentEntity.GridSectionId)).AsInt32().NotNullable();
    }

    public override void Down()
    {
        Delete.Table(nameof(GridContentEntity));
    }
}
