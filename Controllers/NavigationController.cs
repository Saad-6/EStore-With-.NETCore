using EStore.Interfaces;
using EStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EStore.Controllers;

[Route("api/[controller]")]
[ApiController]
public class NavigationController : ControllerBase
{
    private readonly INavigationService _navigationService;
    private readonly ILinkService _linkService;
    public NavigationController(INavigationService navigationService, ILinkService linkService)
    {
        _navigationService = navigationService;
        _linkService = linkService;
    }

    // Get the current navigation configuration
    [HttpGet]
    public async Task<IActionResult> GetNavigation()
    {
        try
        {
            var navigation = await _navigationService.GetNavigation();
            return Ok(navigation);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred: {ex.Message}");
        }
    }

    // Get active navigation links
    [HttpGet("active")]
    public async Task<IActionResult> GetActiveNavigationLinks()
    {
        try
        {
            var links = await _navigationService.GetActiveNavigationLinks();
            return Ok(links);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred: {ex.Message}");
        }
    }

    // Get all available navigation links
    [HttpGet("all")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllAvailableNavigationLinks()
    {
        try
        {
            var links = await _navigationService.GetAllAvailableNavigationLinks();
            return Ok(links);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred: {ex.Message}");
        }
    }

    // Activate a navigation link
    [HttpPost("activate/{linkId}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ActivateNavigationLink(int linkId)
    {
        try
        {
            var response = await _navigationService.ActivateNavigationLink(linkId);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred: {ex.Message}");
        }
    }

    // Deactivate a navigation link
    [HttpPost("deactivate/{linkId}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeactivateNavigationLink(int linkId)
    {
        try
        {
            var response = await _navigationService.DeActivateNavigationLink(linkId);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred: {ex.Message}");
        }
    }

    // Change link display order
    [HttpPost("order")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ChangeLinkDisplayOrder(int linkId, int displayOrder, string type)
    {
        try
        {
            LinkType linkType = type == "navigation" ? LinkType.navigation : LinkType.footer;
            var response = await _linkService.ChangeLinkDisplayOrderAsync(linkId, displayOrder, linkType);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred: {ex.Message}");
        }
    }

    // Toggle categories as links
    [HttpPost("categories")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ToggleCategoriesAsLinks([FromBody] bool active)
    {
        try
        {
            var response = await _navigationService.ActivateCategoriesAsLinks(active);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred: {ex.Message}");
        }
    }

}
