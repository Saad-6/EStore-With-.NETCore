using EStore.Entities;
using FluentMigrator;

namespace EStore.Schema;

[Migration(2997268935)]
public class IconSchema : Migration
{
    public override void Down()
    {
        Delete.Table(nameof(IconEntity));
    }

    public override void Up()
    {
        Create.Table(nameof(IconEntity))
    .WithColumn(nameof(IconEntity.Id)).AsInt32().PrimaryKey().Identity()
    .WithColumn(nameof(IconEntity.Platform)).AsString(50).NotNullable()
    .WithColumn(nameof(IconEntity.LinkUrl)).AsString(int.MaxValue).Nullable()
    .WithColumn(nameof(IconEntity.IsActive)).AsBoolean().Nullable()
    .WithColumn(nameof(IconEntity.FooterId)).AsInt32().Nullable()
    .WithColumn(nameof(IconEntity.DisplayOrder)).AsInt32().Nullable();
    }
}
