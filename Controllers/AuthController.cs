using Azure.Core;
using EStore.Code;
using EStore.DTOs;
using EStore.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EStore.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthRepository _authRepository;
    private readonly IEmailService _emailService;
    private readonly IAppSettingsService _storeSettings;
    public AuthController(IAuthRepository authRepository,
     IEmailService emailService,
     IAppSettingsService storeSettings
     )
    {
      _authRepository = authRepository;
      _emailService = emailService;
      _storeSettings = storeSettings;
    }

    [HttpPost("RequestOTP")]
    public async Task<IActionResult> RequestOTP([FromBody] RequestOTPDTO request)
    {
        var emailSetupIsConfigured = await _storeSettings.IsEmailSetupComplete();
        if(!emailSetupIsConfigured)
        {
            return Ok("SMTP is not currently set up for this site");
        }

        if (request.IsPasswordRecovery)
        {
        var userExists = await _authRepository.UserExists(request.Email);

        if (!userExists)
        {
        return BadRequest("Email Not Linked To A User");
        }

        }
        var response = await _emailService.SendOTPAsync(request.Email);
        // Because we haven't set up Email Account yet so
        if (response.Success)
        {
            return Ok();

        }
        return BadRequest(response.Error);
    }

    [HttpPost("VerifyOTP")]
    public async Task<IActionResult> VerifyOTP([FromBody] VerifyOTPDTO request)
    {
        var emailSetupIsConfigured = await _storeSettings.IsEmailSetupComplete();
        if(!emailSetupIsConfigured)
        {
            return Ok(new {message = "SMTP is not currently set up for this site"});
        }

        var response = await _emailService.VerifyOTPAsync(request.Email,request.OTP);
        // Because we haven't set up Email Account yet so
        if (response.Success)
        {
            return Ok();

        }
        return BadRequest(response.Error);
    }

    [HttpGet("SetUpStatus")]
    public async Task<IActionResult> IsStoreSetupComplete()
    {
        var response = await _storeSettings.IsSiteSetupComplete();
        return Ok(new {IsStoreSetup = response});
        
    }

    [HttpPost("ResetPassword")]
    public async Task<IActionResult> ResetPassword(ResetPasswordDTO model)
    {
        var emailSetupIsConfigured = await _storeSettings.IsEmailSetupComplete();
        if(!emailSetupIsConfigured)
        {
            return StatusCode(500, "SMTP is not currently set up for this site, cannot send an OTP");
        }
        var response = await _authRepository.ResetPassword(model.Email, model.Password);
        if (response.Success)
        {
            return Ok();

        }
        return BadRequest(response.Error);
    }


    [HttpPost("Register")]
    public async Task<IActionResult> Register(SignUpDTO dto)
    {

        var result = await _authRepository.SignUp(dto.Name, dto.Email, dto.Password, dto.ConfirmPassword);

        if (!result.Success)
        {
            return BadRequest(new 
            {
                success = false,
                message = result.Error
            });
        }

        return Ok(new
        {
            success = true,
            message = "User registered successfully" 
        });
    }

    [HttpPost("Login")]
    public async Task<IActionResult> Login([FromBody] LoginDTO dto)
    {
        // the Data object wiill be a userTooken(string), its type is the base object
        var userToken = (await _authRepository.Login(dto.Email, dto.Password)).Data;

        if (string.IsNullOrEmpty(userToken as string))
        {
            return Unauthorized(new { success = false, message = "Invalid email or password" });
        }

        return Ok(new
        {
            success = true,
            token = userToken

        });
    }
}
