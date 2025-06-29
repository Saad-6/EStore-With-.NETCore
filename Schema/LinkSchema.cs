using EStore.Entities;
using FluentMigrator;

namespace EStore.Schema;

[Migration(925628215268)]
public class LinkSchema : Migration
{
    public override void Down()
    {
        Delete.Table(nameof(LinkEntity));
    }

    public override void Up()
    {
        Create.Table(nameof(LinkEntity))
            .WithColumn(nameof(LinkEntity.Id)).AsInt32().PrimaryKey().Identity()
            .WithColumn(nameof(LinkEntity.Name)).AsString(50).NotNullable()
            .WithColumn(nameof(LinkEntity.Url)).AsString(int.MaxValue).Nullable()
            .WithColumn(nameof(LinkEntity.Type)).AsString(50).Nullable()
            .WithColumn(nameof(LinkEntity.NavigationId)).AsInt32().Nullable()
            .WithColumn(nameof(LinkEntity.FooterId)).AsInt32().Nullable()
            .WithColumn(nameof(LinkEntity.NavigationDisplayOrder)).AsInt32().Nullable()
            .WithColumn(nameof(LinkEntity.FooterDisplayOrder)).AsInt32().Nullable()
            .WithColumn(nameof(LinkEntity.IsActive)).AsBoolean().Nullable();

    }
}
