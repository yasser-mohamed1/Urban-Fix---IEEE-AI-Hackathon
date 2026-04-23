using System.ComponentModel.DataAnnotations;

namespace UrbanFix.Application.DTOs.Auth;

public class RegisterDto
{
    [Required(ErrorMessage = "Full name is required")]
    [StringLength(200, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Confirm password is required")]
    [Compare("Password", ErrorMessage = "Passwords do not match")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Invalid phone number")]
    public string? PhoneNumber { get; set; }

    [StringLength(20)]
    public string? NationalId { get; set; }

    [Required(ErrorMessage = "Role is required")]
    public string Role { get; set; } = "Citizen";

    public int? DistrictId { get; set; }
}
