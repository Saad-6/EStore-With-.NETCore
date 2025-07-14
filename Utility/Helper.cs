using System.Security.Cryptography;
using EStore.Models;
using Newtonsoft.Json;

namespace EStore.Utility;

public static class Helper
{
    private const int SaltSize = 16; // 128-bit
    private const int KeySize = 32;  // 256-bit
    private const int Iterations = 10000; // Number of iterations

    public const string CURRENCIES_PATH = "StaticFiles/data/currencies.json";
    
        /// <summary>
    /// Hashes the password with a randomly generated salt.
    /// </summary>
    /// <param name="password">The plain-text password to hash.</param>
    /// <returns>A hashed password in the format: {salt}.{hash}</returns>
    public static string HashPassword(string password)
    {
        using var rng = RandomNumberGenerator.Create();
        byte[] salt = new byte[SaltSize];
        rng.GetBytes(salt);

        using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256);
        byte[] hash = pbkdf2.GetBytes(KeySize);

        // Return the hash and salt as a single string (Base64 encoded)
        return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }
    public static string GenerateRandomId(int length = 10)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        var random = new Random();

        return new string(Enumerable.Repeat(chars, length)
            .Select(s => s[random.Next(s.Length)]).ToArray());
    }

    /// <summary>
    /// Verifies if the provided password matches the hashed password.
    /// </summary>
    /// <param name="password">The plain-text password to verify.</param>
    /// <param name="hashedPassword">The hashed password (in format {salt}.{hash}).</param>
    /// <returns>True if the password matches; otherwise, false.</returns>
    public static bool VerifyPassword(string password, string hashedPassword)
    {
        var parts = hashedPassword.Split('.', 2);
        if (parts.Length != 2)
            throw new FormatException("Invalid hashed password format.");

        byte[] salt = Convert.FromBase64String(parts[0]);
        byte[] hash = Convert.FromBase64String(parts[1]);

        using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256);
        byte[] testHash = pbkdf2.GetBytes(KeySize);

        // Compare byte arrays securely
        return CryptographicOperations.FixedTimeEquals(hash, testHash);
    }
    
    
    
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
