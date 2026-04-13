namespace WeatherApp.Domain.Weather;

public sealed record HourlyForecast(
    DateTimeOffset Time,
    Temperature Temp,
    Condition Condition,
    IconUrl Icon);
