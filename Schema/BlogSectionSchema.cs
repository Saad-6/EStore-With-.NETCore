using EStore.Entities;
using FluentMigrator;

namespace EStore.Schema;

[Migration(20250709200101)]
public class BlogSectionSchema : Migration
{
    public override void Up()
    {
        Create.Table(nameof(BlogSectionEntity))
            .WithColumn(nameof(BlogSectionEntity.Id)).AsInt32().PrimaryKey().Identity()
            .WithColumn(nameof(BlogSectionEntity.PageId)).AsInt32().NotNullable()
            .WithColumn(nameof(BlogSectionEntity.SectionType)).AsInt32().NotNullable()
            .WithColumn(nameof(BlogSectionEntity.DisplayOrder)).AsInt32().NotNullable()
            .WithColumn(nameof(BlogSectionEntity.IsVisible)).AsBoolean().NotNullable().WithDefaultValue(true)
            .WithColumn(nameof(BlogSectionEntity.CssClasses)).AsString().Nullable()
            .WithColumn(nameof(BlogSectionEntity.CoverImageUrl)).AsString().Nullable()
            .WithColumn(nameof(BlogSectionEntity.CustomSettings)).AsString().Nullable()
            .WithColumn(nameof(BlogSectionEntity.Title)).AsString().NotNullable()
            .WithColumn(nameof(BlogSectionEntity.Content)).AsString(int.MaxValue).Nullable()
            .WithColumn(nameof(BlogSectionEntity.Excerpt)).AsString().Nullable()
            .WithColumn(nameof(BlogSectionEntity.AuthorName)).AsString().Nullable()
            .WithColumn(nameof(BlogSectionEntity.PublishedDate)).AsDateTime().Nullable()
            .WithColumn(nameof(BlogSectionEntity.Tags)).AsString().Nullable()
            .WithColumn(nameof(BlogSectionEntity.ShowAuthor)).AsBoolean().NotNullable().WithDefaultValue(true)
            .WithColumn(nameof(BlogSectionEntity.ShowDate)).AsBoolean().NotNullable().WithDefaultValue(true)
            .WithColumn(nameof(BlogSectionEntity.ShowTags)).AsBoolean().NotNullable().WithDefaultValue(true);
    }

    public override void Down()
    {
        Delete.Table(nameof(BlogSectionEntity));
    }
}

