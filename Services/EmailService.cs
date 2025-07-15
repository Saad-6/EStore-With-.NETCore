
using EStore.Entities;
using EStore.Interfaces;
using EStore.Models;
using LinqToDB;
using System.Net.Mail;
using System.Net;
using System.Security.Cryptography;

namespace EStore.Services;

public class EmailService : IEmailService
{
    private readonly IAltDataContext _dataContext;
    private readonly IStaticIdsService _staticIds;
    private readonly ILogRepository _logger;
    private readonly IAppSettingsService _appSettingsService;
    private readonly  IRepository<StoreSettingsEntity> _storeSettings;
    Response response = new();
    public EmailService(
        IAltDataContext dataContext,
        IStaticIdsService staticIdsService,
        ILogRepository logger,
        IRepository<StoreSettingsEntity> storeSettings,
        IAppSettingsService appSettingsService
        )
    
    {
        _dataContext = dataContext;
        _staticIds =  staticIdsService;
        _logger = logger;
        _storeSettings = storeSettings;
        _appSettingsService = appSettingsService;
    }

    public async Task<EmailConfiguration> GetCredentialsAsync()
    {
        var emailConfigId = await _staticIds.GetEmailConfigurationIdAsync();
        var emailConfig = await _dataContext.EmailConfiguration.FirstOrDefaultAsync(m=>m.Id == emailConfigId);
        if( emailConfig == null)
        {
            return null;
        }
        return new EmailConfiguration
        {
            Email = emailConfig.Email,
            Server = emailConfig.Server,
            Password = emailConfig.Password,
            Port = emailConfig.Port,
        };
  
    }

    public async Task<Response> SendOrderConfirmationAsync(string email, UserOrder order)
    {
        var siteSettings = (await _storeSettings.GetAllAsync()).FirstOrDefault();
        var address = order.Address;
        var fullAddress = address.City + address.StreetAddress + "Zip Cod : " + address.ZipCode;
        var siteName = siteSettings?.SiteName ?? "Our Store";

        var subject = $"{siteName} - Order Confirmation #{order.Id}";

        var itemsHtml = string.Join("", order.CartItems.Select(item =>
        {
            var productName = item.Product?.Name ?? "Unknown Product";
            var quantity = item.Quantity;
            var subtotal = item.SubTotal.ToString("C");

            var variantsHtml = item.SelectedVariants != null && item.SelectedVariants.Any()
                ? string.Join("<br/>", item.SelectedVariants.Select(v =>
                    $"<small><i>{v.VariantName}: {v.OptionValue} ({v.PriceAdjustment:+#;-#;0:C})</i></small>"))
                : "<small><i>No variants</i></small>";

            return $@"
        <tr>
            <td style='padding: 10px; border: 1px solid #ddd;'>{productName}<br/>{variantsHtml}</td>
            <td style='padding: 10px; border: 1px solid #ddd;'>{quantity}</td>
            <td style='padding: 10px; border: 1px solid #ddd;'>{subtotal}</td>
        </tr>";
        }));

        var finalAddress = fullAddress ?? "N/A";
        var customerName = order.User?.UserName ?? "Valued Customer";
        var total = order.Total.ToString("C");

        var body = $@"
<html>
<body style=""font-family: Arial, sans-serif; color: #333;"">
  <h2 style=""color: #4CAF50;"">{siteName}</h2>
  <p>Hi {customerName},</p>
  <p>Thank you for your order. Here's your order summary:</p>

  <table style='border-collapse: collapse; width: 100%; margin: 20px 0;'>
    <thead>
      <tr style='background-color: #f2f2f2;'>
        <th style='padding: 10px; border: 1px solid #ddd;'>Item</th>
        <th style='padding: 10px; border: 1px solid #ddd;'>Quantity</th>
        <th style='padding: 10px; border: 1px solid #ddd;'>Subtotal</th>
      </tr>
    </thead>
    <tbody>
      {itemsHtml}
    </tbody>
  </table>

  <p><strong>Total: {total}</strong></p>
  <p><strong>Delivery Address:</strong><br/>{finalAddress}</p>
  <p><strong>Order ID:</strong> {order.Id}<br/>
     <strong>Order Date:</strong> {order.Created:dd MMM yyyy}</p>

  <p>We'll notify you when your order ships. Let us know if you have any questions.</p>

  <br/>
  <p>Cheers,</p>
  <p>The {siteName} Team</p>
</body>
</html>";

        return await SendMail(email, subject, body, isHtml: true);
    }

    public async Task DisableSmtpEmailAsync()
    {
        var emailConfigId = await _staticIds.GetEmailConfigurationIdAsync();
        var emailConfig = await _dataContext.EmailConfiguration.FirstOrDefaultAsync(m=>m.Id == emailConfigId);
        if( emailConfig == null)
        {
            return;
        }
        await _dataContext.DeleteAsync(emailConfig);
        var settings = await _appSettingsService.GetGeneralSettingsAsync();
        settings.IsEmailSetupComplete = false;
        await _dataContext.UpdateAsync(settings);

    }
    public async Task<Response> SendOTPAsync(string email)
    {
        try
        {
        var otpEntity = await _dataContext.OTPs.FirstOrDefaultAsync(m => m.Email == email);
            if (otpEntity != null)
            {
                var ageInMinutes = (DateTime.UtcNow - otpEntity.CreatedAt).TotalMinutes;

                if (ageInMinutes < 10)
                {
                    response.Success = false;
                    response.Error = "OTP already sent. Please wait before requesting a new one.";
                    return response;
                }

                // It's old/expired — clean it up
                await _dataContext.DeleteAsync(otpEntity);

            }

            var siteSettings = (await _storeSettings.GetAllAsync()).FirstOrDefault();
            // Generate OTP
            var otp = GenerateSecureOtp();
            var siteName = siteSettings?.SiteName;
            // Send the Email with OTP

            var subject = $"{siteName} - Your OTP Code";

            var body = $@"
                        <html>
                        <body style=""font-family: Arial, sans-serif; color: #333;"">
                          <h2 style=""color: #4CAF50;"">{siteName}</h2>
                          <p>Hello,</p>
                          <p>Here is your one-time password (OTP) to continue securely on <strong>{siteName}</strong>:</p>
                          <div style=""font-size: 24px; font-weight: bold; margin: 20px 0; background: #f2f2f2; padding: 10px; text-align: center;"">
                            {otp}
                          </div>
                          <p>This code is valid for the next 10 minutes. If you didn’t request this, feel free to ignore this email.</p>
                          <br/>
                        </body>
                        </html>";

            var sendResult = await SendMail(email, subject, body, isHtml: true);

            if (!sendResult.Success) return sendResult;


            // Save the Sent OTP in database for verification
            await _dataContext.InsertAsync(
            new OTPEntity
            {
                Email = email,
                Code = otp,
                CreatedAt = DateTime.UtcNow,

            });
            return response;
        }
        catch (Exception ex)
        {
            return await ReturnError(ex.Message);
        }
    }

    public async Task<Response> SetCredentialsAsync(EmailConfiguration configuration)
    {
        try
        {
            var emailConfigId = await _staticIds.GetEmailConfigurationIdAsync();
            if(emailConfigId != 0)
            {
                return await UpdateCredentialsAsync(configuration);
            }
            await _dataContext.InsertAsync(new EmailConfigurationEntity
            {
                Email = configuration.Email,
                Password = configuration.Password,
                Port = configuration.Port,
                Server = configuration.Server,
            });

        }
        catch (Exception ex)
        {
            return await ReturnError(ex.Message);
        }
        return response;
    }

    public async Task<Response> UpdateCredentialsAsync(EmailConfiguration configuration)
    {
        try
        {
            var emailConfigId = await _staticIds.GetEmailConfigurationIdAsync();
            var emailConfig = await _dataContext.EmailConfiguration.FirstOrDefaultAsync(m=>m.Id == emailConfigId);
            if (emailConfig == null)
            {
                response.Success = false;
                response.Error = "Configuration Not Found";
                return response;
            }
            emailConfig.Password = configuration.Password;
            emailConfig.Port = configuration.Port;
            emailConfig.Server = configuration.Server;
            emailConfig.Email = configuration.Email;
            await _dataContext.UpdateAsync(emailConfig);
            return response;
        }
        catch(Exception ex)
        {
            return await ReturnError(ex.Message);
        }
    }

    public async Task<Response> VerifyOTPAsync(string email, string code)
    {
        var otpEntity = await _dataContext.OTPs.FirstOrDefaultAsync(m => m.Email == email);
        if(otpEntity == null || !string.Equals(otpEntity?.Code, code))
        {
            response.Error = "OTP Not Found";
            response.Success = false;
        }
        if((DateTime.UtcNow - otpEntity.CreatedAt).TotalMinutes > 10)
        {
            response.Error = "OTP Expired";
            response.Success = false;
        }
        if (response.Success)
        {
           await _dataContext.DeleteAsync(otpEntity);
        }
        return response;
    }

    async Task<Response> ReturnError(string message = "An Error Occured")
    {
        response.Success = false;
        response.Error = message;
        await _logger.LogAsync(message);
        return response;
    }

    async Task<Response> SendMail(string reciverEmail, string subject, string body, bool isHtml = false)
    {
        try
        {
        var credentials = await GetCredentialsAsync();
        MailAddress to = new MailAddress(reciverEmail);
        MailAddress from = new MailAddress(credentials.Email);

        MailMessage email = new MailMessage(from, to);
        email.Subject = subject;
        email.Body = body;
        email.IsBodyHtml = isHtml;

        SmtpClient smtp = new SmtpClient();
        smtp.Host = credentials.Server;
        smtp.Port = 587;
        smtp.Credentials = new NetworkCredential(credentials.Email, credentials.Password);
        smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
        smtp.EnableSsl = true;


            smtp.Send(email);
            return response;
        }
        catch (SmtpException ex)
        {
            return await ReturnError(ex.Message);
        }
    }
    public string GenerateSecureOtp()
    {
        var rng = RandomNumberGenerator.GetInt32(1000, 10000);
        return rng.ToString();
    }

}
