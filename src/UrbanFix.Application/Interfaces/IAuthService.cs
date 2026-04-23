using UrbanFix.Application.DTOs.Auth;

namespace UrbanFix.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResultDto> RegisterAsync(RegisterDto dto, CancellationToken cancellationToken = default);
    Task<AuthResultDto> LoginAsync(LoginDto dto, CancellationToken cancellationToken = default);
    Task<AuthResultDto> VerifyOtpAsync(OtpVerificationDto dto, CancellationToken cancellationToken = default);
    Task<AuthResultDto> ResendOtpAsync(string email, CancellationToken cancellationToken = default);
    Task LogoutAsync();
}
