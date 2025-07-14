using EStore.Entities;
using FluentMigrator;

namespace EStore.Schema;

[Migration(20250709200102)]
public class CarouselSectionSchema : Migration
{
    public override void Up()
    {
        Create.Table(nameof(CarouselSectionEntity))
            .WithColumn(nameof(CarouselSectionEntity.Id)).AsInt32().PrimaryKey().Identity()
            .WithColumn(nameof(CarouselSectionEntity.PageId)).AsInt32().NotNullable()
            .WithColumn(nameof(CarouselSectionEntity.SectionType)).AsInt32().NotNullable()
            .WithColumn(nameof(CarouselSectionEntity.DisplayOrder)).AsInt32().NotNullable()
            .WithColumn(nameof(CarouselSectionEntity.IsVisible)).AsBoolean().NotNullable().WithDefaultValue(true)
            .WithColumn(nameof(CarouselSectionEntity.CssClasses)).AsString().Nullable()
            .WithColumn(nameof(CarouselSectionEntity.CustomSettings)).AsString().Nullable()
            .WithColumn(nameof(CarouselSectionEntity.AutoPlay)).AsBoolean().NotNullable().WithDefaultValue(true)
            .WithColumn(nameof(CarouselSectionEntity.AutoPlayInterval)).AsInt32().NotNullable().WithDefaultValue(5000)
            .WithColumn(nameof(CarouselSectionEntity.ShowDots)).AsBoolean().NotNullable().WithDefaultValue(true)
            .WithColumn(nameof(CarouselSectionEntity.ShowArrows)).AsBoolean().NotNullable().WithDefaultValue(true)
            .WithColumn(nameof(CarouselSectionEntity.Height)).AsInt32().Nullable();
    }

    public override void Down()
    {
        Delete.Table(nameof(CarouselSectionEntity));
    }
}

