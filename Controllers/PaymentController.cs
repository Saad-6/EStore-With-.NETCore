using EStore.Entities;
using EStore.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace EStore.Controllers;
[Route("api/[controller]")]
[ApiController]
public class PaymentController : ControllerBase
{
    private readonly IAppSettingsService _appSettings;
    private readonly IPaymentGateway _paymentService;

    public PaymentController(IAppSettingsService appSettings, IPaymentGateway paymentService)
    {
        _appSettings = appSettings;
        _paymentService = paymentService;
    }
    
    [Authorize(Roles = "Admin")]
    [HttpPost("Disable")]
    public async Task<IActionResult> DisablePaymentSettings()
    {
        await _appSettings.DisableEPaymentMethodAsync();
        return Ok();
    }
    
    [HttpGet("Status")]
    public async Task<IActionResult> PaymentMethodStatus()
    {
        var status = await _appSettings.EPaymentIsConfiguredAsync();
        return Ok(new {EPaymentSetup =  status});
    }
    [HttpGet("Current")]
    public async Task<IActionResult> GetCurrentPaymentMethod()
    {
        var currentPaymentMethod = await _paymentService.GetActiveEPaymentMethodAsync();
        return Ok(currentPaymentMethod);
    }
    
    [Authorize(Roles = "Admin")]
    [HttpPost("Update")] 
    public async Task<IActionResult> AddOrUpdatePaymentMethod([FromForm] PaymentGatewayEntity entity)
    {
        var response = await _paymentService.UpdatePaymentMethodAsync(entity);
        if (!response.Success)
        {
            return BadRequest(new { error = response.Error });
        }
        return Ok();
    }
    
}