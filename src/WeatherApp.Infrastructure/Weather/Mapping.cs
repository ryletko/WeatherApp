using System.Globalization;
using WeatherApp.Domain.Weather;
using WeatherApp.Infrastructure.Weather.Dto;

namespace WeatherApp.Infrastructure.Weather;

internal static class Mapping
{
    public static CurrentWeather ToCurrent(CurrentJsonDto dto)
    {
        var c = dto.Current ?? throw new InvalidOperationException("Missing 'current'");
        var cond = c.Condition ?? throw new InvalidOperationException("Missing 'current.condition'");
        return new CurrentWeather(
            new Temperature(c.TempC),
            new Condition(cond.Text),
            new IconUrl(cond.Icon),
            new Humidity(c.Humidity),
            new WindSpeed(c.WindKph));
    }

    public static (IReadOnlyList<HourlyForecast> Hourly, IReadOnlyList<DailyForecast> Daily)
        ToForecast(ForecastJsonDto dto, TimeZoneInfo tz)
    {
        var days = dto.Forecast?.ForecastDay
            ?? throw new InvalidOperationException("Missing 'forecast.forecastday'");

        var hourly = new List<HourlyForecast>();
        var daily  = new List<DailyForecast>();

        foreach (var d in days)
        {
            if (string.IsNullOrEmpty(d.Date))
                throw new InvalidOperationException("Missing 'forecastday.date'");

            var date = DateOnly.ParseExact(d.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            var day = d.Day ?? throw new InvalidOperationException("Missing 'day'");
            var dayCond = day.Condition ?? throw new InvalidOperationException("Missing 'day.condition'");

            daily.Add(new DailyForecast(
                date,
                new Temperature(day.MinTempC),
                new Temperature(day.MaxTempC),
                new Condition(dayCond.Text),
                new IconUrl(dayCond.Icon)));

            foreach (var h in d.Hour)
            {
                if (string.IsNullOrEmpty(h.Time))
                    throw new InvalidOperationException("Missing 'hour.time'");

                var hourCond = h.Condition ?? throw new InvalidOperationException("Missing 'hour.condition'");

                // API returns wall-clock time in the city's timezone; attach the matching offset
                // (TZ-aware so DST transitions get the correct UTC instant).
                var parsed = DateTime.ParseExact(h.Time, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
                var time = new DateTimeOffset(parsed, tz.GetUtcOffset(parsed));
                hourly.Add(new HourlyForecast(
                    time,
                    new Temperature(h.TempC),
                    new Condition(hourCond.Text),
                    new IconUrl(hourCond.Icon)));
            }
        }

        return (hourly, daily);
    }
}
