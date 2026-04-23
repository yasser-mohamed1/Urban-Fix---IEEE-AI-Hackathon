namespace UrbanFix.Infrastructure.Options;

public class EmailOptions
{
    public const string SectionName = "EmailSettings";

    public string SmtpServer { get; set; } = "smtp.gmail.com";
    public int Port { get; set; } = 587;
    public string SenderEmail { get; set; } = string.Empty;
    public string SenderName { get; set; } = "UrbanFix Aswan";
    public string AppPassword { get; set; } = string.Empty;
    public bool EnableSsl { get; set; } = true;
}
