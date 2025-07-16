using EStore.DTOs;
using EStore.Entities;
using EStore.Interfaces;
using EStore.Models;
using EStore.Services;
using EStore.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EStore.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StoreSettingsController : ControllerBase
{
    private readonly IEmailService _emailService;
    private readonly IAppSettingsService _appSettingsService;
    private Response response = new Response();
    private const string CURRENCIES_PATH = "StaticFiles/data/currencies.json";
    public StoreSettingsController(
        IAppSettingsService appSettingsService,
        IEmailService emailService)
    {

        _appSettingsService = appSettingsService;
        _emailService = emailService;
    }
    
    [HttpPost("Setup")]
    public async Task<IActionResult> SetupStore([FromForm] StoreSetupDto setupData)
    {
            // Validate the incoming data
            if (!ModelState.IsValid)
            {
                return BadRequest(new { success = false, message = "Invalid data provided", errors = ModelState });
            }
            
            response = await _appSettingsService.SetUpStoreDetails(setupData);

            if (response.Success)
            {
                return Ok(new { success = true, message = "Store setup completed successfully!" });
                
            }

            return BadRequest(new { sucess = false, message = response.Error });
    }

    // Get General Store Settings
    [HttpGet]
    public async Task<IActionResult> GetStoreSettings()
    {
        var settings = await _appSettingsService.GetGeneralSettingsAsync();

        if(settings == null) return NotFound();

        return Ok(settings);
    }

    
    
    // Get Email Settings
    [Authorize(Roles = "Admin")]
    [HttpGet("Email")]
    public async Task<IActionResult> GetEmailSettings()
    {
        var emailSettings = await _emailService.GetCredentialsAsync();

        if (emailSettings == null) return NoContent();

        return Ok(emailSettings);
    }

    // Create/Update Email Settings
    [Authorize(Roles = "Admin")]
    [HttpPost("Email/settings")]
    public async Task<IActionResult> CreateOrUpdateEmailSettings([FromBody] EmailConfiguration emailConfiguration, string operation)
    {
        if(emailConfiguration == null)
        {
            return BadRequest();
        }

        if(operation == Operation.Add.ToString().ToLower())
        {
            response = await _emailService.SetCredentialsAsync(emailConfiguration);
        }
        else
        {
            response = await _emailService.UpdateCredentialsAsync(emailConfiguration);
        }

        if (response.Success)
        {
            return Ok();
        }

        return BadRequest(response.Error);
    }
    
    // Get Email Settings
    [Authorize(Roles = "Admin")]
    [HttpPost("Email/Disable")]
    public async Task<IActionResult> DisableEmailSettings()
    {
        await _appSettingsService.DisableSmtpEmailAsync();
        return Ok();
    }
    
    
    // Create/Update General Store Settings GET/UPDATE ( URL(Domain), Logo, Favicon, Google Fonts API, SIte Name etc..

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> CreateOrUpdateStoreSettings([FromForm] StoreSettingsDTO dto)
    {
        if (string.IsNullOrEmpty(dto.URL))
        {
            return BadRequest(new { message = "Invalid URL" });
        }

        var currentSettings = await _appSettingsService.AddOrUpdateGeneralSettingsAsync(dto);

        return Ok(currentSettings);
    }

    // Get Delivery Settings GET/Update

    [HttpGet("Delivery")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetActiveDeliverySettings()
    {
        var deliverySettings = await _appSettingsService.GetDeliverySettingsAsync();

        return Ok(deliverySettings);
    }

    // Create/Update Delivery Settings

    [HttpPost("Delivery/update")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateOrUpdateDeliverySettings([FromBody] DeliveryDTO dto)
    {
         response = await _appSettingsService.UpdateDeliverySettingsAsync(dto);
        if (response.Success)
        {
            return Ok();
        }

        return BadRequest(response.Error);
    }


    // Get Available Currencies from a static file

    [HttpGet("Currency/available")]
    public async Task<IActionResult> GetAvailableCurrencies()
    {
        var currencies = Helper.GetSimplifiedCurrencies(Helper.CURRENCIES_PATH);

        return Ok(currencies);
    }

    // Get currently activated currency
   
    [HttpGet("Currency/active")]
    public async Task<IActionResult> GetActiveCurrency()
    {
        var currency = await _appSettingsService.GetCurrencySettingsAsync();

        return Ok(currency);
    }
    
    [HttpGet("Delivery/Settings")]
    public async Task<IActionResult> GetDeliverySettings()
    {
        var currency = await _appSettingsService.GetDeliverySettingsAsync();
    
        return Ok(currency);
    }

    // Activate/Update currency
    [HttpPost("Currency")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AddOrUpdateCurrency(CurrencyDTO currencyDTO)
    {
        var response = await _appSettingsService.AddOrUpdateActiveCurrencyAsync(currencyDTO);
        if (response.Success)
        {
            return Ok(currencyDTO);
        }
        return BadRequest(response.Error);
    }
}
