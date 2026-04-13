namespace WeatherApp.Domain.Weather;

public readonly record struct WindSpeed
{
    public double Kph { get; }

    public WindSpeed(double kph)
    {
        if (double.IsNaN(kph) || double.IsInfinity(kph))
            throw new ArgumentException("Wind speed must be a finite number.", nameof(kph));
        if (kph is < 0 or > 500)
            throw new ArgumentOutOfRangeException(nameof(kph),
                "Wind speed out of plausible range (0..500 km/h).");

        Kph = kph;
    }
}
