using EStore.Entities;
using FluentMigrator;

namespace EStore.Schema;

[Migration(20250709200104)]
public class ReviewSectionSchema : Migration
{
    public override void Up()
    {
        Create.Table(nameof(ReviewSectionEntity))
            .WithColumn(nameof(ReviewSectionEntity.Id)).AsInt32().PrimaryKey().Identity()
            .WithColumn(nameof(ReviewSectionEntity.PageId)).AsInt32().NotNullable()
            .WithColumn(nameof(ReviewSectionEntity.SectionType)).AsInt32().NotNullable()
            .WithColumn(nameof(ReviewSectionEntity.DisplayOrder)).AsInt32().NotNullable()
            .WithColumn(nameof(ReviewSectionEntity.IsVisible)).AsBoolean().NotNullable().WithDefaultValue(true)
            .WithColumn(nameof(ReviewSectionEntity.CssClasses)).AsString().Nullable()
            .WithColumn(nameof(ReviewSectionEntity.CustomSettings)).AsString().Nullable()
            .WithColumn(nameof(ReviewSectionEntity.MaxReviews)).AsInt32().NotNullable().WithDefaultValue(5)
            .WithColumn(nameof(ReviewSectionEntity.ShowRating)).AsBoolean().NotNullable().WithDefaultValue(true)
            .WithColumn(nameof(ReviewSectionEntity.ShowDate)).AsBoolean().NotNullable().WithDefaultValue(true)
            .WithColumn(nameof(ReviewSectionEntity.ShowImages)).AsBoolean().NotNullable().WithDefaultValue(true)
            .WithColumn(nameof(ReviewSectionEntity.MinRating)).AsInt32().Nullable();
    }

    public override void Down()
    {
        Delete.Table(nameof(ReviewSectionEntity));
    }
}
