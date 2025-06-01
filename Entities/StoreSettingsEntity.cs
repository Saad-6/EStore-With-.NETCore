using EStore.Models;
using LinqToDB.Mapping;


namespace EStore.Entities;

[Table(Name = "StoreSettingsEntity")]
public class StoreSettingsEntity : SiteSettings
{
    // General
    [PrimaryKey, Identity]
    public new int Id { get; set; }

    [Column(Name = "IsSetupComplete ", CanBeNull = false)]
    public bool IsSetupComplete  { get; set; } = false;

    [Column(Name = "IsEmailSetupComplete", CanBeNull = false)]
    public bool IsEmailSetupComplete  { get; set; } = false;

    [Column(Name = "EPaymentSetup", CanBeNull = true)]
    public bool EPaymentSetup  { get; set; } = false;

    [Column(Name = "URL"), NotNull]
    public override string URL {  get; set; } = "http//localhost:3000";// Domain

    [Column(Name = "SiteName"), NotNull]
    public string SiteName { get; set; } = "Your Site Name";

    [Column(Name = "LogoURL"), Nullable]
    public string LogoURL { get; set; } 

    [Column(Name = "FaviconURL"), Nullable]
    public string FaviconURL { get; set; }

    [Column(Name = "GoogleFontsAPIKey"), Nullable]
    public string GoogleFontsAPIKey { get; set; }

    [Column(Name = "MaintenanceMode"), NotNull]
    public bool MaintenanceMode { get; set; } = false;

    // Currency
    [Column(Name = "CurrencyEntityId", CanBeNull = true)]
    public int CurrencyEntityId { get; set; }

    // Delivery
    [Column(Name = "DeliveryEntiyId", CanBeNull = true)]
    public int DeliveryEntiyId { get; set; }

}
