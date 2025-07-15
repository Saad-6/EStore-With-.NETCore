using EStore.Models;

namespace EStore.Interfaces;

public interface IEmailService
{
    Task<Response> SendOTPAsync(string email);
    Task DisableSmtpEmailAsync();
    Task<Response> VerifyOTPAsync(string email, string code);
    Task<Response> SetCredentialsAsync(EmailConfiguration configuration); 
    Task<Response> UpdateCredentialsAsync(EmailConfiguration configuration);
    Task<EmailConfiguration> GetCredentialsAsync();
    Task<Response> SendOrderConfirmationAsync(string email, UserOrder order);

}
