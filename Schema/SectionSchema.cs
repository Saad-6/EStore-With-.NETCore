using EStore.Entities;
using FluentMigrator;

namespace EStore.Schema;

[Migration(79155157839356)]
public class SectionSchema : Migration
{
    public override void Up()
    {
        Create.Table(nameof(SectionEntity))
            .WithColumn(nameof(SectionEntity.Id)).AsInt32().PrimaryKey().Identity()
            .WithColumn(nameof(SectionEntity.PageId)).AsInt32().NotNullable()
            .WithColumn(nameof(SectionEntity.DisplayOrder)).AsInt32().NotNullable()
            .WithColumn(nameof(SectionEntity.IsVisible)).AsBoolean().NotNullable().WithDefaultValue(true)
            .WithColumn(nameof(SectionEntity.CssClasses)).AsString().Nullable()
            .WithColumn(nameof(SectionEntity.CustomSettings)).AsString().Nullable()
            ;
    }

    public override void Down()
    {
        Delete.Table(nameof(SectionEntity));
    }
}
