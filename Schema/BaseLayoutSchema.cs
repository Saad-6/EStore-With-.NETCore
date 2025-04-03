using EStore.Entities;
using FluentMigrator;

namespace EStore.Schema;

[Migration(639562043)]
public class BaseLayoutSchema : Migration
{
    public override void Down()
    {
        Delete.Table(nameof(BaseLayoutEntity));
    }

    public override void Up()
    {
        Create.Table(nameof(BaseLayoutEntity))
            .WithColumn(nameof(BaseLayoutEntity.Id)).AsInt32().PrimaryKey().Identity()
            .WithColumn(nameof(BaseLayoutEntity.FontEntityId)).AsInt32().Nullable()
            .WithColumn(nameof(BaseLayoutEntity.TopStripEntityId)).AsInt32().Nullable();

    }
}
