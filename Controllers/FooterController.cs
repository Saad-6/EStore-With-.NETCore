using EStore.DTOs;
using EStore.Interfaces;
using EStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace EStore.Controllers;

[Route("api/[controller]")]
[ApiController]
public class FooterController : ControllerBase
{
    private readonly IFooterService _footerService;
    private readonly ILinkService _linkService;
    public FooterController(IFooterService footerService, ILinkService linkService)
    {
        _footerService = footerService;
        _linkService = linkService;
    }

    [HttpGet]
    public async Task<IActionResult> GetFooter()
    {
        var footer = await _footerService.GetFooter();
        if(footer == null) return NotFound();
        return Ok(footer);
    }

    [HttpGet("AllFooterLinks")]
    public async Task<IActionResult> GetAvailableFooterLinks()
    {
        var availableFooterLinks = await _footerService.GetAllAvailableFooterLinks();

        return Ok(availableFooterLinks);
    }

    [HttpGet("ActiveFooterLinks")]
    public async Task<IActionResult> GetActiveFooterLinks()
    {
        var activeFooterLinks = await _footerService.GetActiveFooterLinks();

        return Ok(activeFooterLinks);
    }

    [HttpPost("Link/Status")]
    public async Task<IActionResult> FooterLinkStatus(int linkId, bool activate)
    {
        var response = new Response();
        if (activate)
        {

            response = await _footerService.ActivateFooterLink(linkId);
        }
        else
        {
            response = await _footerService.DeActivateFooterLink(linkId);

        }
        return ReturnResult(response);
    }
    [HttpGet("Icons")]
    public async Task<IActionResult> GetAllFooterIcons()
    {
        var activeFooterLinks = await _footerService.GetAllIcons();

        return Ok(activeFooterLinks);
    }
    [HttpGet("Icons/Active")]
    public async Task<IActionResult> GetActiveFooterIcons()
    {
        var activeFooterLinks = await _footerService.GetActiveIcons();

        return Ok(activeFooterLinks);
    }

    [HttpPost("Icon/Status")]
    public async Task<IActionResult> IconStatus(int iconId,bool activate)
    {
        var response = new Response();
        if (activate)
        {

         response = await _footerService.ActivateIcon(iconId);
        }
        else
        {
         response = await _footerService.DeActivateIcon(iconId);

        }
        return ReturnResult(response);
    }
    [HttpPost("Icon/url")]
    public async Task<IActionResult> ChangeIconLink([FromBody] IconLinkDTO icon)
    {
        if(icon == null || icon.IconId == 0 || string.IsNullOrEmpty(icon.URL))
        {
            return BadRequest("Fields not populated");
        }
        var response =  await _footerService.ChangeIconLink(icon.IconId, icon.URL);

        return ReturnResult(response);

    }

    [HttpPost("Aboutus")]
    public async Task<IActionResult> UpdateAboutUs([FromBody] UpdateAboutUsDTO aboutUs)
    {

        if(aboutUs == null || string.IsNullOrEmpty(aboutUs.Content))
        {
            return BadRequest("Content Cannot be empty");
        }

        var response = await _footerService.UpdateAboutUs(aboutUs.Content);

        return ReturnResult(response);
    }
    [HttpGet("Aboutus")]
    public async Task<IActionResult> Get()
    {

        var response = await _footerService.GetAboutUs();

        if (response == null) return NoContent();

        return Ok(JsonSerializer.Serialize(response));
    }

    IActionResult ReturnResult(Response response)
    {
        if (response.Success)
        {
            return Ok();
        }
        return BadRequest(response.Error);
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
}
