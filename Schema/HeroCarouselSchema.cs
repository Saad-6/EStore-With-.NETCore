using EStore.Entities;
using FluentMigrator;

namespace EStore.Schema;

[Migration(20250709220100)]
public class HeroCarouselEntitySchema : Migration
{
    public override void Up()
    {
        Create.Table(nameof(HeroCarouselEntity))
            .WithColumn(nameof(HeroCarouselEntity.Id)).AsInt32().PrimaryKey().Identity()
            .WithColumn(nameof(HeroCarouselEntity.ImageUrl)).AsString().Nullable()
            .WithColumn(nameof(HeroCarouselEntity.Title)).AsString().Nullable()
            .WithColumn(nameof(HeroCarouselEntity.Subtitle)).AsString().Nullable()
            .WithColumn(nameof(HeroCarouselEntity.ButtonText)).AsString().Nullable()
            .WithColumn(nameof(HeroCarouselEntity.ButtonUrl)).AsString().Nullable()
            .WithColumn(nameof(HeroCarouselEntity.CarouselSectionId)).AsInt32().NotNullable();
    }

    public override void Down()
    {
        Delete.Table(nameof(HeroCarouselEntity));
    }
}
