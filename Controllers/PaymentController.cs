using EStore.Entities;
using EStore.Interfaces;
using EStore.Models.Order;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EStore.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PaymentController : ControllerBase
{
    private readonly IAppSettingsService _appSettings;
    private readonly IPaymentGateway _paymentService;
    private readonly IPaymentGatewayHandler _paymentConfig;
    private readonly IPaymentGatewayFactory _paymentGatewayFactory;

    public PaymentController(IAppSettingsService appSettings, IPaymentGateway paymentService, IPaymentGatewayHandler paymentConfig, IPaymentGatewayFactory paymentGatewayFactory)
    {
        _appSettings = appSettings;
        _paymentService = paymentService;
        _paymentConfig = paymentConfig;
        _paymentGatewayFactory = paymentGatewayFactory;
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
        return Ok(new { EPaymentSetup = status });
    }
    [HttpGet("Current")]
    public async Task<IActionResult> GetCurrentPaymentMethod()
    {
        var currentPaymentMethod = await _paymentConfig.GetActiveEPaymentMethodAsync();
        return Ok(currentPaymentMethod);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("Update")]
    public async Task<IActionResult> AddOrUpdatePaymentMethod([FromForm] PaymentGatewayEntity entity)
    {
        var response = await _paymentConfig.UpdatePaymentMethodAsync(entity);
        if (!response.Success)
        {
            return BadRequest(new { error = response.Error });
        }
        return Ok();
    }

    [HttpGet("verify/{paymentId}")]
    public async Task<IActionResult> VerifyPayment(string paymentId)
    {
        var paymentService = await _paymentGatewayFactory.GetPaymentGatewayAsync();
        var result = await paymentService.VerifyPaymentAsync(paymentId);
        if (!result)
        {
            return BadRequest(new { error = "An error occurred while processing your payment" });
        }
        return Ok(result);
    }

    [HttpPost("verify-order/{orderId}")]
    public async Task<IActionResult> VerifyAndUpdateOrderStatus(string orderId)
    {
        try
        {
            var paymentService = await _paymentGatewayFactory.GetPaymentGatewayAsync();

            // Cast to StripePaymentGateway to access the verification method
            if (paymentService is EStore.Services.StripePaymentGateway stripeService)
            {
                var result = await stripeService.VerifyAndUpdatePaymentStatusAsync(orderId);
                if (result.Success)
                {
                    return Ok(result.Data);
                }
                return BadRequest(new { error = result.Error });
            }

            return BadRequest(new { error = "Payment gateway does not support verification" });
        }
        catch (Exception ex)
        {
            await _appSettings.GetGeneralSettingsAsync(); // Just to use the injected service
            return StatusCode(500, new { error = "An error occurred while verifying payment" });
        }
    }

    [HttpPost("webhook")]
    [DisableRequestSizeLimit]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> StripeWebhook([FromServices] ILogger<PaymentController> logger)
    {
        try
        {
            logger.LogInformation("Webhook endpoint hit");

            // Enable request body buffering
            Request.EnableBuffering();

            var paymentService = await _paymentGatewayFactory.GetPaymentGatewayAsync();
            var result = await paymentService.HandleWebhookAsync(Request);

            if (result)
            {
                logger.LogInformation("Webhook processed successfully");
                return Ok();
            }

            logger.LogWarning("Webhook signature verification failed");
            return BadRequest(new { error = "Webhook signature verification failed" });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error processing webhook");
            return StatusCode(500, new { error = ex.Message });
        }
    }

}