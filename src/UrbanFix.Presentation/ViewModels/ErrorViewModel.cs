namespace UrbanFix.Presentation.ViewModels;

/// <summary>
/// Placeholder to establish the ViewModels namespace.
/// ViewModels will be added as features are implemented.
/// </summary>
public class ErrorViewModel
{
    public string? RequestId { get; set; }
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    public string? Message { get; set; }
}
