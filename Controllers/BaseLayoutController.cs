using EStore.DTOs;
using EStore.Entities;
using EStore.Interfaces;
using EStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EStore.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BaseLayoutController : ControllerBase
{
    private readonly IFontService _fontService;
    private readonly IConfiguration _configuration;
    private readonly IStripService _stripService;
    private readonly IRepository<StoreSettingsEntity> _siteSettings;
    public BaseLayoutController(IConfiguration configuration, IFontService fontService, IStripService stripService, IRepository<StoreSettingsEntity> siteSettings)
    {
        _configuration = configuration;
        _fontService = fontService;
        _stripService = stripService;
        _siteSettings = siteSettings;
    }

    [HttpGet("GoogleFonts")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetGoogleFonts()
    {
        var settings = (await _siteSettings.GetAllAsync()).FirstOrDefault();

        //var apiKey = _configuration["GoogleFonts:ApiKey"];

        var apiKey = settings?.GoogleFontsAPIKey ?? "";
        if (string.IsNullOrEmpty(apiKey))
        {
            return BadRequest("Google Fonts API key is not configured, Please Configure it in Site Settings");
        }

        try
        {
            using var httpClient = new HttpClient();
            var response = await httpClient.GetAsync($"https://www.googleapis.com/webfonts/v1/webfonts?key={apiKey}&sort=popularity");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return Ok(content);
            }

            return StatusCode((int)response.StatusCode, "Failed to fetch fonts from Google API");
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred: {ex.Message}");
        }
    }

    [HttpGet("Active")]
    public async Task<IActionResult> GetActiveFont()
    {
        var font = await _fontService.GetActiveFontAsync();
        if (font == null)
        {
            return Ok();
        }

        return Ok(font);
    }

    [HttpPost("Activate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ActivateFont([FromBody] FontActivateDTO model)
    {
        if (model == null)
        {
            return BadRequest("Invalid font data");
        }

        try
        {
            await _fontService.ActivateFontAsync(model);
            return Ok();
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred: {ex.Message}");
        }
    }

    // Get the current strip configuration
    [HttpGet("strip")]
    public async Task<IActionResult> GetStrip()
    {
        try
        {
            var strip = await _stripService.GetStrip();
            return Ok(strip);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred: {ex.Message}");
        }
    }

    // Update strip properties (colors and active status)
    [HttpPut("strip")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateStrip([FromBody] TopStripEntity model)
    {
        if (model == null)
        {
            return BadRequest("Invalid strip data");
        }

        try
        {
            var response = await _stripService.UpdateStrip(model);
            if(response.Success)
            {
                return Result(response);
            }
            return BadRequest(response);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred: {ex.Message}");
        }
    }

    // Add a new text to the strip
    [HttpPost("strip/text")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AddStripText([FromBody] string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return BadRequest("Text cannot be empty");
        }

        try
        {
            var response = await _stripService.AddStripText(text);
            return Result(response);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred: {ex.Message}");
        }
    }

    // Update an existing strip text
    [HttpPut("strip/text/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateStripText(int id, [FromBody] string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return BadRequest("Text cannot be empty");
        }

        try
        {
            var response = await _stripService.UpdateStripText(text, id);
            return Result(response);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred: {ex.Message}");
        }
    }

    // Delete a strip text
    [HttpDelete("strip/text/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteStripText(int id)
    {
        try
        {
            var response = await _stripService.DeleteStripText(id);
            return Result(response);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred: {ex.Message}");
        }
    }
    IActionResult Result(Response response)
    {
        if (response.Success)
        {
            return Ok(response);
        }
        return BadRequest(response);
    }
}
