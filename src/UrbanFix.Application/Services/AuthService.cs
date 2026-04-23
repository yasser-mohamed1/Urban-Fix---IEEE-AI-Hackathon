using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using UrbanFix.Application.DTOs.Auth;
using UrbanFix.Application.Interfaces;
using UrbanFix.Domain.Entities;
using UrbanFix.Domain.Enums;

namespace UrbanFix.Application.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IEmailService _emailService;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IEmailService emailService,
        ILogger<AuthService> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task<AuthResultDto> RegisterAsync(RegisterDto dto, CancellationToken cancellationToken = default)
    {
        var existingUser = await _userManager.FindByEmailAsync(dto.Email);
        if (existingUser is not null)
            return AuthResultDto.Failure("An account with this email already exists.");

        // Validate role — only allow self-registration for Citizen and Technician
        var allowedRoles = new[] { UserRole.Citizen, UserRole.Technician };
        if (!allowedRoles.Contains(dto.Role))
            return AuthResultDto.Failure("Invalid role selected. Only Citizen and Technician can self-register.");

        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            FullName = dto.FullName,
            PhoneNumber = dto.PhoneNumber,
            NationalId = string.IsNullOrWhiteSpace(dto.NationalId) ? null : dto.NationalId,
            DistrictId = dto.DistrictId,
            IsEmailVerified = false,
            CreatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => e.Description).ToList();
            return AuthResultDto.Failure("Registration failed.", errors);
        }

        await _userManager.AddToRoleAsync(user, dto.Role);

        // Generate and send OTP
        var otpCode = GenerateOtp();
        user.OtpCode = otpCode;
        user.OtpExpiresAt = DateTime.UtcNow.AddMinutes(5);
        await _userManager.UpdateAsync(user);

        try
        {
            await _emailService.SendOtpAsync(dto.Email, otpCode, cancellationToken);
            _logger.LogInformation("OTP sent to {Email} for registration verification", dto.Email);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send OTP email to {Email}", dto.Email);
            // Don't fail registration if email send fails — user can resend
        }

        return AuthResultDto.OtpRequired(dto.Email, "Registration successful. Please verify your email with the OTP sent.");
    }

    public async Task<AuthResultDto> LoginAsync(LoginDto dto, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user is null)
            return AuthResultDto.Failure("Invalid email or password.");

        if (!user.IsActive)
            return AuthResultDto.Failure("Your account has been deactivated. Please contact support.");

        if (!user.IsEmailVerified)
        {
            // Resend OTP automatically
            var otpCode = GenerateOtp();
            user.OtpCode = otpCode;
            user.OtpExpiresAt = DateTime.UtcNow.AddMinutes(5);
            await _userManager.UpdateAsync(user);

            try
            {
                await _emailService.SendOtpAsync(dto.Email, otpCode, cancellationToken);
                _logger.LogInformation("OTP resent to {Email} for pending verification", dto.Email);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to resend OTP email to {Email}", dto.Email);
            }

            return AuthResultDto.OtpRequired(dto.Email, "Please verify your email first. A new OTP has been sent.");
        }

        var result = await _signInManager.PasswordSignInAsync(
            user, dto.Password, dto.RememberMe, lockoutOnFailure: true);

        if (result.IsLockedOut)
            return AuthResultDto.Failure("Account is locked due to multiple failed attempts. Please try again later.");

        if (!result.Succeeded)
            return AuthResultDto.Failure("Invalid email or password.");

        user.LastLoginAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);

        var roles = await _userManager.GetRolesAsync(user);
        var primaryRole = roles.FirstOrDefault() ?? UserRole.Citizen;

        _logger.LogInformation("User {Email} logged in with role {Role}", dto.Email, primaryRole);

        return AuthResultDto.Success("Login successful.", dto.Email, user.Id, primaryRole);
    }

    public async Task<AuthResultDto> VerifyOtpAsync(OtpVerificationDto dto, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user is null)
            return AuthResultDto.Failure("User not found.");

        if (user.IsEmailVerified)
        {
            // Already verified — just sign them in if password check passed elsewhere
            await _signInManager.SignInAsync(user, isPersistent: false);
            var existingRoles = await _userManager.GetRolesAsync(user);
            return AuthResultDto.Success("Email already verified.", dto.Email, user.Id, existingRoles.FirstOrDefault() ?? UserRole.Citizen);
        }

        if (user.OtpCode != dto.OtpCode)
            return AuthResultDto.Failure("Invalid OTP code.");

        if (user.OtpExpiresAt < DateTime.UtcNow)
            return AuthResultDto.Failure("OTP has expired. Please request a new one.");

        user.IsEmailVerified = true;
        user.EmailConfirmed = true;
        user.OtpCode = null;
        user.OtpExpiresAt = null;
        await _userManager.UpdateAsync(user);

        await _signInManager.SignInAsync(user, isPersistent: false);

        var roles = await _userManager.GetRolesAsync(user);
        var primaryRole = roles.FirstOrDefault() ?? UserRole.Citizen;

        _logger.LogInformation("User {Email} verified OTP and logged in", dto.Email);

        return AuthResultDto.Success("Email verified successfully.", dto.Email, user.Id, primaryRole);
    }

    public async Task<AuthResultDto> ResendOtpAsync(string email, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user is null)
            // Return generic message to prevent email enumeration
            return AuthResultDto.OtpRequired(email, "If an account exists, a new OTP has been sent to your email.");

        if (user.IsEmailVerified)
            return AuthResultDto.Failure("Email is already verified. Please log in.");

        var otpCode = GenerateOtp();
        user.OtpCode = otpCode;
        user.OtpExpiresAt = DateTime.UtcNow.AddMinutes(5);
        await _userManager.UpdateAsync(user);

        try
        {
            await _emailService.SendOtpAsync(email, otpCode, cancellationToken);
            _logger.LogInformation("OTP resent to {Email}", email);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send OTP email to {Email}", email);
            return AuthResultDto.Failure("Failed to send OTP. Please check your email address and try again.");
        }

        return AuthResultDto.OtpRequired(email, "A new OTP has been sent to your email.");
    }

    public async Task LogoutAsync()
    {
        await _signInManager.SignOutAsync();
    }

    private static string GenerateOtp()
    {
        return RandomNumberGenerator.GetInt32(100000, 999999).ToString();
    }
}