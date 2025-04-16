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
    private readonly IRepository<StoreSettingsEntity> _siteSettingsRepository;
    private readonly IEmailService _emailService;
    private readonly IAppSettingsService _appSettingsService;
    private readonly FileHandler _fileHandler;
    private Response response = new Response();
    private const string DIRECTORY = "StaticFiles";
    private const string SUB_DIRECTORY = "images/site";
    private const string CURRENCIES_PATH = "StaticFiles/data/currencies.json";
    public StoreSettingsController(IRepository<StoreSettingsEntity> siteSettingsRepository, FileHandler fileHandler, IAppSettingsService appSettingsService, IEmailService emailService)
    {
        _siteSettingsRepository = siteSettingsRepository;
        _fileHandler = fileHandler;
        _appSettingsService = appSettingsService;
        _emailService = emailService;
    }

    // Helper Function
    private async Task<StoreSettingsEntity?> GetSettings()
    {
        var all = await _siteSettingsRepository.GetAllAsync();
        if (all.Count != 1)
        {
            return null; 
        }
        var settings = all.First();

        return settings;
    }

    // Endpoint
    [HttpGet]
    public async Task<IActionResult> GetSiteSettings()
    {
        var settings = await GetSettings();

        if (settings == null) return NotFound();

        settings.LogoURL = settings.URL + '/' + settings.LogoURL;
        settings.FaviconURL = settings.URL + '/' + settings.FaviconURL;

        return Ok(settings);
    }
    [Authorize(Roles = "Admin")]
    [HttpGet("Email")]
    public async Task<IActionResult> GetEmailSettings()
    {
        var emailSettings = await _emailService.GetCredentialsAsync();

        if (emailSettings == null) return NoContent();

        return Ok(emailSettings);
    }
    [Authorize(Roles = "Admin")]
    [HttpPost("Email/settinngs")]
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
    // General Settings GET/UPDATE ( URL(Domain), Logo, Favicon, Google Fonts API, SIte Name etc..

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> CreateOrUpdateSiteSettings([FromForm] SiteSettingsDTO dto)
    {
        if (string.IsNullOrEmpty(dto.URL))
        {
            return BadRequest(new { message = "Invalid URL" });
        }
        // Since there is no specific repository for dealing  with SiteSettings, We have to be explicit in the controller
        var currentSettings = await GetSettings();
        var isNew = currentSettings == null;

        if(isNew)
        {
            currentSettings = new StoreSettingsEntity();
        }
        string? logoUrl = null;
        string? faviconUrl = null;

        if (dto.Logo != null)
        {
             _fileHandler.DeleteFile(currentSettings.LogoURL); // Delete Existing Image if any
            var result = await _fileHandler.SaveFileAsync(dto.Logo, DIRECTORY, SUB_DIRECTORY);
            logoUrl = result.Data as string;
        }

        if (dto.Favicon != null)
        {
            _fileHandler.DeleteFile(currentSettings.FaviconURL); // Delete Existing Image if any
            var result = await _fileHandler.SaveFileAsync(dto.Favicon, DIRECTORY, SUB_DIRECTORY);
            faviconUrl = result.Data as string;
        }

        currentSettings.URL = dto.URL;
        currentSettings.SiteName = dto.SiteName;
        currentSettings.MaintenanceMode = dto.MaintenanceMode;
        currentSettings.LogoURL = logoUrl;
        currentSettings.FaviconURL = faviconUrl;
        currentSettings.GoogleFontsAPIKey = dto.GoogleFontsAPIKey;

        if (isNew)
        {
            await _siteSettingsRepository.SaveAsync(currentSettings);
        }
        else
        {
            await _siteSettingsRepository.UpdateAsync(currentSettings);
        }

        currentSettings.LogoURL = currentSettings.URL + '/' + currentSettings.LogoURL;
        currentSettings.FaviconURL = currentSettings.URL + '/' + currentSettings.FaviconURL;

        return Ok(currentSettings);
    }

    // Delivery Settings GET/Update

    [HttpGet("Delivery")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetActiveDeliverySettings()
    {
        var deliverySettings = await _appSettingsService.GetDeliverySettingsAsync();

        return Ok(deliverySettings);
    }

    [HttpGet("Delivery/update")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateDeliverySettings(DeliveryDTO dto)
    {
        var response = await _appSettingsService.UpdateDeliverySettingsAsync(dto);
        if (response.Success)
        {
            return Ok();
        }

        return BadRequest(response.Error);
    }


    // Currency GET/UPDATE

    [HttpGet("Currency/available")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAvailableCurrencies()
    {
        var currencies = Helper.GetSimplifiedCurrencies(CURRENCIES_PATH);

        return Ok(currencies);
    }

    [HttpGet("Currency/active")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetActiveCurrency()
    {
        var currency = await _appSettingsService.GetCurrencySettingsAsync();

        return Ok(currency);
    }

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
