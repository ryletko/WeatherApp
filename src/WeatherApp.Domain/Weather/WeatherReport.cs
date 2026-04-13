namespace WeatherApp.Domain.Weather;

public sealed record WeatherReport(
    CurrentWeather Current,
    IReadOnlyList<HourlyForecast> Hourly,
    IReadOnlyList<DailyForecast> Daily);
