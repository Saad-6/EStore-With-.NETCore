using EStore.Entities;
using FluentMigrator;

namespace EStore.Schema;

[Migration(86739647)]
public class EmailConfigurationSchema : Migration
{
    public override void Down()
    {
        Delete.Table(nameof(EmailConfigurationEntity));
    }

    public override void Up()
    {
        Create.Table(nameof(EmailConfigurationEntity))
              .WithColumn(nameof(EmailConfigurationEntity.Id)).AsInt32().PrimaryKey().Identity()
             .WithColumn(nameof(EmailConfigurationEntity.Port)).AsInt32().NotNullable()
             .WithColumn(nameof(EmailConfigurationEntity.Email)).AsString(300).NotNullable()
             .WithColumn(nameof(EmailConfigurationEntity.Password)).AsString(1000).NotNullable()
             .WithColumn(nameof(EmailConfigurationEntity.Server)).AsString(100).NotNullable();
    }
}
