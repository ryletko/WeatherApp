namespace WeatherApp.Domain.Weather;

public readonly record struct City
{
    public string Name { get; }
    public Location Location { get; }
    public TimeZoneInfo TimeZone { get; }

    public City(string name, Location location, TimeZoneInfo timeZone)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name must not be empty.", nameof(name));
        ArgumentNullException.ThrowIfNull(timeZone);

        Name = name;
        Location = location;
        TimeZone = timeZone;
    }

    public static readonly City Moscow = new(
        "Москва",
        new Location(55.7558, 37.6173),
        TimeZoneInfo.FindSystemTimeZoneById("Europe/Moscow"));

    public static readonly City Default = Moscow;
}
