using System.ComponentModel.DataAnnotations;

namespace EStore.DTOs;

// Updated DTO with generic payment gateway support
public class StoreSetupDto
{
    // Basic Information (Step 1)
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string SiteName { get; set; } = string.Empty;

    // Domain & Branding (Step 2)
    [StringLength(255)]
    public string? Domain { get; set; }

    public IFormFile? Logo { get; set; }

    public IFormFile? Favicon { get; set; }

    // Currency Settings (Step 3)
    [Required]
    [StringLength(3, MinimumLength = 3)] // Currency codes are 3 characters
    public string Currency { get; set; } = string.Empty;

    [Required]
    public bool CurrencyLeftOriented { get; set; } = true;

    // Standard Delivery (Step 4)
    [Required]
    [Range(0, double.MaxValue, ErrorMessage = "Delivery fee must be 0 or greater")]
    public double StandardDeliveryFee { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Delivery days must be at least 1")]
    public int StandardDeliveryDays { get; set; }

    // Email SMTP Settings (Step 5) - All optional but recommended
    [StringLength(255)]
    public string? EmailServer { get; set; }

    [Range(1, 65535, ErrorMessage = "Port must be between 1 and 65535")]
    public int EmailPort { get; set; } = 587;

    [EmailAddress]
    [StringLength(255)]
    public string? EmailAddress { get; set; }

    [StringLength(255)]
    public string? EmailPassword { get; set; }

    // Google Fonts API (Step 6) - Optional
    [StringLength(255)]
    public string? GoogleFontApiKey { get; set; }

    // Generic Payment Gateway Integration (Step 7) - Optional but highly recommended
    [StringLength(50)]
    public string? PaymentGatewayName { get; set; } // "Stripe" or "PayPal"

    [StringLength(300)]
    public string? PaymentSecretKey { get; set; }

    [StringLength(300)]
    public string? PaymentPublicKey { get; set; }

    [StringLength(300)]
    public string? PaymentWebhookSecret { get; set; }

    // Admin Account (Step 8) - All required
    [Required]
    [EmailAddress]
    [StringLength(255)]
    public string AdminEmail { get; set; } = string.Empty;

    [Required]
    [StringLength(50, MinimumLength = 3)]
    public string AdminUsername { get; set; } = string.Empty;

    [Required]
    [StringLength(255, MinimumLength = 8)]
    public string AdminPassword { get; set; } = string.Empty;
}

// Payment Gateway Configuration DTO for better organization
public class PaymentGatewayConfigurationDto
{
    [Required]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty; // "Stripe" or "PayPal"

    [StringLength(300)]
    public string? SecretKey { get; set; }

    [StringLength(300)]
    public string? PublicKey { get; set; }

    [StringLength(300)]
    public string? WebhookSecret { get; set; }

    public bool IsLiveMode { get; set; } = false; // To distinguish test vs live keys
}

// Response DTOs
public class SetupResponseDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public object? Data { get; set; }
}