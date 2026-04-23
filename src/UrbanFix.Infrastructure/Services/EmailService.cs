using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using UrbanFix.Application.Interfaces;
using UrbanFix.Infrastructure.Options;

namespace UrbanFix.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly EmailOptions _options;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IOptions<EmailOptions> options, ILogger<EmailService> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public async Task SendEmailAsync(string toEmail, string subject, string htmlBody, CancellationToken cancellationToken = default)
    {
        using var client = new SmtpClient(_options.SmtpServer, _options.Port)
        {
            Credentials = new NetworkCredential(_options.SenderEmail, _options.AppPassword),
            EnableSsl = _options.EnableSsl
        };

        var message = new MailMessage
        {
            From = new MailAddress(_options.SenderEmail, _options.SenderName),
            Subject = subject,
            Body = htmlBody,
            IsBodyHtml = true
        };
        message.To.Add(toEmail);

        await client.SendMailAsync(message, cancellationToken);
        _logger.LogInformation("Email sent to {Email} with subject: {Subject}", toEmail, subject);
    }

    public async Task SendOtpAsync(string toEmail, string otpCode, CancellationToken cancellationToken = default)
    {
        var subject = "UrbanFix — Email Verification Code";
        var body = $@"
<!DOCTYPE html>
<html dir=""ltr"" lang=""en"">
<head><meta charset=""utf-8""></head>
<body style=""font-family: 'Segoe UI', Arial, sans-serif; background-color: #f8fafc; padding: 40px 20px;"">
    <div style=""max-width: 480px; margin: 0 auto; background: #ffffff; border-radius: 16px; padding: 40px; box-shadow: 0 4px 24px rgba(0,0,0,0.08);"">
        <div style=""text-align: center; margin-bottom: 32px;"">
            <h1 style=""color: #1E3A8A; font-size: 28px; margin: 0;"">UrbanFix</h1>
            <p style=""color: #6B7280; font-size: 14px; margin-top: 4px;"">Aswan City Infrastructure Platform</p>
        </div>
        <h2 style=""color: #111827; font-size: 20px; text-align: center; margin-bottom: 8px;"">Verify Your Email</h2>
        <p style=""color: #6B7280; text-align: center; font-size: 15px; margin-bottom: 24px;"">
            Use the code below to verify your email address. This code expires in 5 minutes.
        </p>
        <div style=""background: linear-gradient(135deg, #1E3A8A 0%, #0D9488 100%); border-radius: 12px; padding: 24px; text-align: center; margin-bottom: 24px;"">
            <span style=""color: #ffffff; font-size: 36px; font-weight: 700; letter-spacing: 8px;"">{otpCode}</span>
        </div>
        <p style=""color: #9CA3AF; text-align: center; font-size: 13px;"">
            If you didn't request this code, you can safely ignore this email.
        </p>
        <hr style=""border: none; border-top: 1px solid #E5E7EB; margin: 24px 0;"">
        <p style=""color: #9CA3AF; text-align: center; font-size: 12px;"">
            &copy; {DateTime.UtcNow.Year} UrbanFix — Aswan, Egypt
        </p>
    </div>
</body>
</html>";

        await SendEmailAsync(toEmail, subject, body, cancellationToken);
    }
}
