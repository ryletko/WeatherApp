namespace WeatherApp.Domain.Weather;

public readonly record struct Temperature
{
    public double Celsius { get; }

    public Temperature(double celsius)
    {
        if (double.IsNaN(celsius) || double.IsInfinity(celsius))
            throw new ArgumentException("Temperature must be a finite number.", nameof(celsius));
        if (celsius is < -100 or > 70)
            throw new ArgumentOutOfRangeException(nameof(celsius),
                "Temperature out of plausible Earth range (-100..70 °C).");

        Celsius = celsius;
    }
}
