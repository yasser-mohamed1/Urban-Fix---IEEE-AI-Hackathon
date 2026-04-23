namespace UrbanFix.Domain.Enums;

public static class UserRole
{
    public const string Citizen = "Citizen";
    public const string Technician = "Technician";
    public const string DistrictManager = "DistrictManager";
    public const string Governor = "Governor";

    public static readonly string[] All = [Citizen, Technician, DistrictManager, Governor];
}
