namespace WeatherApp.Domain.Weather;

public sealed record DailyForecast(
    DateOnly Date,
    Temperature Min,
    Temperature Max,
    Condition Condition,
    IconUrl Icon);
