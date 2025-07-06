namespace EStore.Models;

public class StoreSettingsDTO
{
    public int? Id { get; set; }
    public string URL { get; set; }
    public string SiteName { get; set; }
    public IFormFile? Logo { get; set; }
    public IFormFile? Favicon { get; set; }
    public string? GoogleFontsAPIKey { get; set; }
    public bool? MaintenanceMode { get; set; }
}
