using EStore.Entities;
using FluentMigrator;

namespace EStore.Schema;

[Migration(9576159243)]
public class TopStripSchema : Migration
{
    public override void Down()
    {
        Delete.Table(nameof(TopStripEntity));
    }

    public override void Up()
    {
        Create.Table(nameof(TopStripEntity))
            .WithColumn(nameof(TopStripEntity.Id)).AsInt32().PrimaryKey().Identity()
            .WithColumn(nameof(TopStripEntity.TextColor)).AsString(50).Nullable()
            .WithColumn(nameof(TopStripEntity.BackgroundColor)).AsString(50).Nullable()
            .WithColumn(nameof(TopStripEntity.IsActive)).AsBoolean().NotNullable();


    }
}
