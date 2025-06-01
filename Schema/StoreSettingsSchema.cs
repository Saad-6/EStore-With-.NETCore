using EStore.Entities;
using FluentMigrator;

namespace EStore.Schema;

[Migration(2523525596368)]
public class StoreSettingsSchema : Migration
{
    public override void Up()
    {
        Create.Table(nameof(StoreSettingsEntity))
             .WithColumn(nameof(StoreSettingsEntity.Id)).AsInt32().PrimaryKey().Identity()
             .WithColumn(nameof(StoreSettingsEntity.CurrencyEntityId)).AsInt32().Nullable()
             .WithColumn(nameof(StoreSettingsEntity.DeliveryEntiyId)).AsInt32().Nullable()
             .WithColumn(nameof(StoreSettingsEntity.IsEmailSetupComplete)).AsBoolean().NotNullable()
             .WithColumn(nameof(StoreSettingsEntity.IsSetupComplete)).AsBoolean().NotNullable()
             .WithColumn(nameof(StoreSettingsEntity.EPaymentSetup)).AsBoolean().NotNullable()
             .WithColumn(nameof(StoreSettingsEntity.URL)).AsString().NotNullable()
             .WithColumn(nameof(StoreSettingsEntity.SiteName)).AsString(200).Nullable()
             .WithColumn(nameof(StoreSettingsEntity.LogoURL)).AsString(500).Nullable()
             .WithColumn(nameof(StoreSettingsEntity.FaviconURL)).AsString(500).Nullable()
             .WithColumn(nameof(StoreSettingsEntity.GoogleFontsAPIKey)).AsString(int.MaxValue).Nullable()
             .WithColumn(nameof(StoreSettingsEntity.MaintenanceMode)).AsBoolean().Nullable();
    }
    public override void Down()
    {
        Delete.Table(nameof(StoreSettingsEntity));
    }
}
