using EStore.Entities;
using FluentMigrator;

namespace EStore.Schema;

[Migration(2071593706)]
public class NavigatinSchema : Migration
{
    public override void Down()
    {
        Delete.Table(nameof(NavigationEntity));
    }

    public override void Up()
    {
        Create.Table(nameof(NavigationEntity))
            .WithColumn(nameof(NavigationEntity.Id)).AsInt32().PrimaryKey().Identity()
            .WithColumn(nameof(NavigationEntity.IsAllCategories)).AsBoolean().Nullable()
            .WithColumn(nameof(NavigationEntity.IsSticky)).AsBoolean().Nullable();
    }
}
