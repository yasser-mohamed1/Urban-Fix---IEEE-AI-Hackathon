namespace UrbanFix.Domain.ValueObjects;

public class GeoLocation
{
    public double Latitude { get; private set; }
    public double Longitude { get; private set; }

    private GeoLocation() { } // EF Core

    public GeoLocation(double latitude, double longitude)
    {
        if (latitude < -90 || latitude > 90)
            throw new ArgumentOutOfRangeException(nameof(latitude), "Latitude must be between -90 and 90.");
        if (longitude < -180 || longitude > 180)
            throw new ArgumentOutOfRangeException(nameof(longitude), "Longitude must be between -180 and 180.");

        Latitude = latitude;
        Longitude = longitude;
    }

    /// <summary>
    /// Calculates the distance in kilometers between two geo locations using the Haversine formula.
    /// Used for duplicate detection within a radius.
    /// </summary>
    public double DistanceToKm(GeoLocation other)
    {
        const double R = 6371; // Earth's radius in km
        var dLat = ToRadians(other.Latitude - Latitude);
        var dLon = ToRadians(other.Longitude - Longitude);
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(ToRadians(Latitude)) * Math.Cos(ToRadians(other.Latitude)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return R * c;
    }

    private static double ToRadians(double degrees) => degrees * Math.PI / 180.0;

    public override bool Equals(object? obj)
    {
        if (obj is not GeoLocation other) return false;
        return Math.Abs(Latitude - other.Latitude) < 0.0001 &&
               Math.Abs(Longitude - other.Longitude) < 0.0001;
    }

    public override int GetHashCode() => HashCode.Combine(
        Math.Round(Latitude, 4),
        Math.Round(Longitude, 4)
    );

    public override string ToString() => $"{Latitude:F6}, {Longitude:F6}";
}
