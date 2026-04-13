namespace WeatherApp.Domain.Weather;

public readonly record struct Humidity
{
    public int Percent { get; }

    public Humidity(int percent)
    {
        if (percent is < 0 or > 100)
            throw new ArgumentOutOfRangeException(nameof(percent),
                "Humidity must be in range 0..100 %.");

        Percent = percent;
    }
}
