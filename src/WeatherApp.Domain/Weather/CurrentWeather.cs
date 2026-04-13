namespace WeatherApp.Domain.Weather;

public sealed record CurrentWeather(
    Temperature Temp,
    Condition Condition,
    IconUrl Icon,
    Humidity Humidity,
    WindSpeed Wind);
