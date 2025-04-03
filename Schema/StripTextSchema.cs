using EStore.Entities;
using FluentMigrator;

namespace EStore.Schema;

[Migration(563258293)]
public class StripTextSchema : Migration
{
    public override void Down()
    {
        Delete.Table(nameof(StripTextEntity));
    }

    public override void Up()
    {
        Create.Table(nameof(StripTextEntity))
            .WithColumn(nameof(StripTextEntity.Id)).AsInt32().PrimaryKey().Identity()
            .WithColumn(nameof(StripTextEntity.StripId)).AsInt32().Nullable()
            .WithColumn(nameof(StripTextEntity.Text)).AsString(500).Nullable();
    }
}
