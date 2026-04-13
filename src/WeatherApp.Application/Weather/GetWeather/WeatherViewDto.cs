namespace WeatherApp.Application.Weather.GetWeather;

public sealed record WeatherViewDto(
    CurrentDto Current,
    IReadOnlyList<HourlyDto> Hourly,
    IReadOnlyList<DailyDto> Daily);

public sealed record CurrentDto(
    double TempC,
    string Condition,
    string IconUrl,
    int Humidity,
    double WindKph);

public sealed record HourlyDto(
    DateTimeOffset Time,
    double TempC,
    string Condition,
    string IconUrl);

public sealed record DailyDto(
    DateOnly Date,
    double MinC,
    double MaxC,
    string Condition,
    string IconUrl);
