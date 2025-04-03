using EStore.Entities;
using FluentMigrator;

namespace EStore.Schema;

[Migration(540556192592)]
public class FontSchema : Migration
{
    public override void Down()
    {
        Delete.Table(nameof(FontEntity));
    }

    public override void Up()
    {
        Create.Table(nameof(FontEntity))
            .WithColumn(nameof(FontEntity.Id)).AsInt32().PrimaryKey().Identity()
            .WithColumn(nameof(FontEntity.Family)).AsString(350).Nullable()
            .WithColumn(nameof(FontEntity.Category)).AsString(350).Nullable()
            .WithColumn(nameof(FontEntity.Variants)).AsString(350).Nullable()
            .WithColumn(nameof(FontEntity.Subsets)).AsString(350).Nullable()
            .WithColumn(nameof(FontEntity.Files)).AsString(int.MaxValue).Nullable()
            .WithColumn(nameof(FontEntity.IsActive)).AsBoolean().Nullable()
            .WithColumn(nameof(FontEntity.LastUpdated)).AsDateTime().Nullable();

    }
}
