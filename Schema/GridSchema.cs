using EStore.Entities;
using FluentMigrator;

namespace EStore.Schema;

[Migration(20250709200103)]
public class GridSectionSchema : Migration
{
    public override void Up()
    {
        Create.Table(nameof(GridSectionEntity))
            .WithColumn(nameof(GridSectionEntity.Id)).AsInt32().PrimaryKey().Identity()
            .WithColumn(nameof(GridSectionEntity.PageId)).AsInt32().NotNullable()
            .WithColumn(nameof(GridSectionEntity.SectionType)).AsInt32().NotNullable()
            .WithColumn(nameof(GridSectionEntity.DisplayOrder)).AsInt32().NotNullable()
            .WithColumn(nameof(GridSectionEntity.IsVisible)).AsBoolean().NotNullable().WithDefaultValue(true)
            .WithColumn(nameof(GridSectionEntity.CssClasses)).AsString().Nullable()
            .WithColumn(nameof(GridSectionEntity.CustomSettings)).AsString().Nullable()
            .WithColumn(nameof(GridSectionEntity.GridTitle)).AsString().Nullable()
            .WithColumn(nameof(GridSectionEntity.GridType)).AsInt32().NotNullable()
            .WithColumn(nameof(GridSectionEntity.MaxItems)).AsInt32().NotNullable().WithDefaultValue(6)
            .WithColumn(nameof(GridSectionEntity.FilterCriteria)).AsString().Nullable()
            .WithColumn(nameof(GridSectionEntity.ShowPagination)).AsBoolean().NotNullable().WithDefaultValue(false);
    }

    public override void Down()
    {
        Delete.Table(nameof(GridSectionEntity));
    }
}

