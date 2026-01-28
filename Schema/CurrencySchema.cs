using EStore.Entities;
using FluentMigrator;

namespace EStore.Schema;

[Migration(2836268800)]
public class CurrencySchema : Migration
{
    public override void Up()
    {
        Create.Table(nameof(CurrencyEntity))
            .WithColumn(nameof(CurrencyEntity.Id)).AsInt32().PrimaryKey().Identity()
            .WithColumn(nameof(CurrencyEntity.Code)).AsString(10).Nullable()
            .WithColumn(nameof(CurrencyEntity.Name)).AsString(100).Nullable()
            .WithColumn(nameof(CurrencyEntity.Symbol)).AsString(20).Nullable()
            .WithColumn(nameof(CurrencyEntity.LeftOriented)).AsBoolean().Nullable();

    }

    public override void Down()
    {
        Delete.Table(nameof(CurrencyEntity));
    }
}