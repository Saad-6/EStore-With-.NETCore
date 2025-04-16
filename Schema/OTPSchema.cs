using EStore.Entities;
using FluentMigrator;

namespace EStore.Schema;

[Migration(093659275)]
public class OTPSchema : Migration
{
    public override void Down()
    {
        Delete.Table(nameof(OTPEntity));
    }

    public override void Up()
    {
        Create.Table(nameof(OTPEntity))
    .WithColumn(nameof(OTPEntity.Id)).AsInt32().PrimaryKey().Identity()
    .WithColumn(nameof(OTPEntity.Code)).AsString(6).NotNullable()
    .WithColumn(nameof(OTPEntity.Email)).AsString(100).NotNullable()
    .WithColumn(nameof(OTPEntity.CreatedAt)).AsDateTime().NotNullable();
    }
}
