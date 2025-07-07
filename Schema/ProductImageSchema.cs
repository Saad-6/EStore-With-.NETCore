using EStore.Entities;
using FluentMigrator;

namespace EStore.Schema;


[Migration(24023111407)]
public class ProductImageSchema : Migration
{
    public override void Up()
    {
        Create.Table(nameof(ProductImageEntity))
            .WithColumn(nameof(ProductImageEntity.Id)).AsInt32().PrimaryKey().Identity()
            .WithColumn(nameof(ProductImageEntity.AltText)).AsString().NotNullable()
            .WithColumn(nameof(ProductImageEntity.ProductId)).AsInt32().Nullable()
            .WithColumn(nameof(ProductImageEntity.VariantOptionsEntityId)).AsInt32().Nullable()
            .WithColumn(nameof(ProductImageEntity.Url)).AsString(2000).NotNullable();

        // Index for ProductId
        Create.Index($"IX_{nameof(ProductImageEntity)}_{nameof(ProductImageEntity.ProductId)}")
            .OnTable(nameof(ProductImageEntity))
            .OnColumn(nameof(ProductImageEntity.ProductId)).Ascending();
        // Index for VariantOptionID
        Create.Index($"IX_{nameof(ProductImageEntity)}_{nameof(ProductImageEntity.VariantOptionsEntityId)}")
            .OnTable(nameof(ProductImageEntity))
            .OnColumn(nameof(ProductImageEntity.VariantOptionsEntityId)).Ascending();

    }

    public override void Down()
    {
        Delete.Table(nameof(ProductImageEntity));
    }
}
