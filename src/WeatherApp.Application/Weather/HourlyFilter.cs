using WeatherApp.Domain.Weather;

namespace WeatherApp.Application.Weather;

public static class HourlyFilter
{
    public static IEnumerable<HourlyForecast> Filter(
        IEnumerable<HourlyForecast> hours,
        DateTimeOffset now)
    {
        var tomorrow = now.Date.AddDays(1);
        return hours
            .Where(h => h.Time > now && h.Time.Date <= tomorrow)
            .OrderBy(h => h.Time);
    }
}
