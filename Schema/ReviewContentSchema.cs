using EStore.Entities;

namespace EStore.Schema;

using FluentMigrator;

[Migration(20250709230300)] 
public class ReviewContentEntitySchema : Migration
{
    public override void Up()
    {
        Create.Table(nameof(ReviewContentEntity))
            .WithColumn(nameof(ReviewContentEntity.Id)).AsInt32().PrimaryKey().Identity()
            .WithColumn(nameof(ReviewContentEntity.ReviewId)).AsInt32().NotNullable()
            .WithColumn(nameof(ReviewContentEntity.ReviewSectionId)).AsInt32().NotNullable();
    }

    public override void Down()
    {
        Delete.Table(nameof(ReviewContentEntity));
    }
}
