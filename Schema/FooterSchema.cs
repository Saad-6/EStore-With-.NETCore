using EStore.Entities;
using FluentMigrator;

namespace EStore.Schema;

[Migration(273610935836)]
public class FooterSchema : Migration
{
    public override void Down()
    {
        Delete.Table(nameof(FooterEntity));
    }

    public override void Up()
    {
        Create.Table(nameof(FooterEntity))
          .WithColumn(nameof(FooterEntity.Id)).AsInt32().PrimaryKey().Identity()
          .WithColumn(nameof(FooterEntity.AboutUsText)).AsString(1500).Nullable();

    }
}
