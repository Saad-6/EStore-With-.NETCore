namespace EStore.Models;

public class SimplifiedCurrency
{
    public string Key { get; set; }  // Currency code (e.g., "AED")
    public string Name { get; set; } // Full name of the currency (e.g., "United Arab Emirates Dirham")
    public string Symbol { get; set; } // Currency symbol (e.g., "د.إ.")
    public bool LeftOriented { get; set; } = true;// Currency symbol (e.g., "د.إ.")
}