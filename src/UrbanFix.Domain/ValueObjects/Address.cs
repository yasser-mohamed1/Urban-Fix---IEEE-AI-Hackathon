namespace UrbanFix.Domain.ValueObjects;

public class Address
{
    public string Street { get; private set; } = string.Empty;
    public string District { get; private set; } = string.Empty;
    public string City { get; private set; } = "Aswan";
    public string? Landmark { get; private set; }

    private Address() { } // EF Core

    public Address(string street, string district, string? landmark = null, string city = "Aswan")
    {
        if (string.IsNullOrWhiteSpace(street))
            throw new ArgumentException("Street is required.", nameof(street));
        if (string.IsNullOrWhiteSpace(district))
            throw new ArgumentException("District is required.", nameof(district));

        Street = street;
        District = district;
        City = city;
        Landmark = landmark;
    }

    public override string ToString()
    {
        var parts = new List<string> { Street };
        if (!string.IsNullOrWhiteSpace(Landmark)) parts.Add(Landmark);
        parts.Add(District);
        parts.Add(City);
        return string.Join(", ", parts);
    }
}
