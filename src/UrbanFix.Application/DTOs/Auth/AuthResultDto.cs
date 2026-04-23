namespace UrbanFix.Application.DTOs.Auth;

public class AuthResultDto
{
    public bool Succeeded { get; set; }
    public string? Message { get; set; }
    public string? Email { get; set; }
    public string? UserId { get; set; }
    public string? Role { get; set; }
    public bool RequiresOtpVerification { get; set; }
    public List<string> Errors { get; set; } = [];

    public static AuthResultDto Success(string? message = null, string? email = null, string? userId = null, string? role = null)
        => new() { Succeeded = true, Message = message, Email = email, UserId = userId, Role = role };

    public static AuthResultDto Failure(string message, List<string>? errors = null)
        => new() { Succeeded = false, Message = message, Errors = errors ?? [] };

    public static AuthResultDto OtpRequired(string email, string? message = null)
        => new() { Succeeded = true, RequiresOtpVerification = true, Email = email, Message = message };
}
