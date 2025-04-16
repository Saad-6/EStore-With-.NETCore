using EStore.Models;
using Newtonsoft.Json;

namespace EStore.Utility;

public static class Helper
{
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
}
