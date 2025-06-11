using EStore.Models;
using Newtonsoft.Json;

namespace EStore.Utility;

public static class Helper
{
    public const string CURRENCIES_PATH = "StaticFiles/data/currencies.json";
    // Define a method to read and process the JSON file
    private static Dictionary<string, dynamic> ReadCurrencyJson(string filePath)
    {
        try
        {
            // Read the JSON file
            string jsonContent = File.ReadAllText(filePath);

            // Parse it into a dictionary
            var currencies = JsonConvert.DeserializeObject<Dictionary<string, dynamic>>(jsonContent);
            return currencies;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error reading or parsing JSON: " + ex.Message);
            return null;
        }
    }

    // Check for nullability for a list of string, if even one is null, return false
    public static bool IsNotNullOrEmptyListOfString(params string[] arr)
    {
        foreach(var str in arr)
        {
            if (string.IsNullOrEmpty(str))
            {
                return false;
            }
        }
        return true;
    }

    // Static method to return a list of simplified currency objects
    public static List<SimplifiedCurrency> GetSimplifiedCurrencies(string filePath)
    {
        var currencies = ReadCurrencyJson(filePath);
        if (currencies == null) return new List<SimplifiedCurrency>();

        var simplifiedList = new List<SimplifiedCurrency>();

        // Loop through each currency in the JSON and create a simplified object
        foreach (var currency in currencies)
        {
            var simplifiedCurrency = new SimplifiedCurrency
            {
                Key = currency.Key, // Currency code (e.g., "AED")
                Name = currency.Value.name, // Full name (e.g., "United Arab Emirates Dirham")
                Symbol = currency.Value.symbol, // Currency symbol (e.g., "د.إ.")
                LeftOriented = true,
            };

            simplifiedList.Add(simplifiedCurrency);
        }

        return simplifiedList;
    }
    public static string? GetCurrencyNameBySymbol(string symbol, string filePath)
    {
        var currencies = GetSimplifiedCurrencies(filePath);

        // Normalize input symbol (in case user passes lowercase, etc.)
        var match = currencies.FirstOrDefault(c => string.Equals(c.Key, symbol, StringComparison.OrdinalIgnoreCase));

        return match?.Name;
    }

}
