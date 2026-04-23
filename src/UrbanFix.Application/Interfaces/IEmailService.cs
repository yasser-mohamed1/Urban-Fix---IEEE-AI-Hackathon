namespace UrbanFix.Application.Interfaces;

public interface IEmailService
{
    Task SendEmailAsync(string toEmail, string subject, string htmlBody, CancellationToken cancellationToken = default);
    Task SendOtpAsync(string toEmail, string otpCode, CancellationToken cancellationToken = default);
}
