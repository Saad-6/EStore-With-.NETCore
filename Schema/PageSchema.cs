using FluentMigrator;
using EStore.Entities;
using EStore.Models;

namespace EStore.Migrations;

    [Migration(202507062001)]
    public class PageSchema : Migration
    {
        public override void Up()
        {
            Create.Table(nameof(PageEntity))
                .WithColumn(nameof(PageEntity.Id)).AsInt32().PrimaryKey().Identity()
                .WithColumn(nameof(PageEntity.Title)).AsString(255).NotNullable()
                .WithColumn(nameof(PageEntity.Slug)).AsString(255).NotNullable()
                .WithColumn(nameof(PageEntity.Content)).AsString(int.MaxValue).NotNullable()
                .WithColumn(nameof(PageEntity.Excerpt)).AsString(500).Nullable()
                .WithColumn(nameof(PageEntity.CoverImageUrl)).AsString(500).Nullable()
                .WithColumn(nameof(PageEntity.AuthorName)).AsString(255).Nullable()
                .WithColumn(nameof(PageEntity.Tags)).AsString(500).Nullable()
                .WithColumn(nameof(PageEntity.IsPublished)).AsBoolean().NotNullable().WithDefaultValue(false)
                .WithColumn(nameof(PageEntity.PublishedAt)).AsDateTime().Nullable()
                .WithColumn(nameof(PageEntity.UpdatedAt)).AsDateTime().Nullable()
                .WithColumn(nameof(PageEntity.PageType)).AsInt32().NotNullable().WithDefaultValue((int)PageType.BlogPost)
                .WithColumn(nameof(PageEntity.SEOId)).AsInt32().Nullable();

            // Indexes
            Create.Index($"IX_{nameof(PageEntity)}_{nameof(PageEntity.Slug)}")
                .OnTable(nameof(PageEntity))
                .OnColumn(nameof(PageEntity.Slug)).Ascending()
                .WithOptions().Unique();
            
        }

        public override void Down()
        {
            Delete.Table(nameof(PageEntity));
        }
    }
