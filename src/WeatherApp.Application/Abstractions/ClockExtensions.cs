using WeatherApp.Domain.Weather;

namespace WeatherApp.Application.Abstractions;

public static class ClockExtensions
{
    public static DateTimeOffset NowIn(this IClock clock, City city) =>
        TimeZoneInfo.ConvertTime(clock.UtcNow, city.TimeZone);
}
