using MediatR;
using WeatherApp.Application.Abstractions;
using WeatherApp.Domain.Abstractions;
using WeatherApp.Domain.Weather;

namespace WeatherApp.Application.Weather.GetWeather;

public sealed class GetWeatherQueryHandler
    : IRequestHandler<GetWeatherQuery, Result<WeatherViewDto>>
{
    private readonly IWeatherRepository _repo;
    private readonly IClock _clock;

    public GetWeatherQueryHandler(IWeatherRepository repo, IClock clock)
    {
        _repo = repo;
        _clock = clock;
    }

    public async Task<Result<WeatherViewDto>> Handle(GetWeatherQuery request, CancellationToken ct)
    {
        var city = City.Default;
        var now = _clock.NowIn(city);

        var report = await _repo.GetAsync(city, ct);
        return report.Map(r => ToView(r, now));
    }

    private static WeatherViewDto ToView(WeatherReport r, DateTimeOffset now) =>
        new(
            new CurrentDto(
                r.Current.Temp.Celsius,
                r.Current.Condition.Text,
                r.Current.Icon.Value,
                r.Current.Humidity.Percent,
                r.Current.Wind.Kph),
            HourlyFilter.Filter(r.Hourly, now)
                .Select(h => new HourlyDto(h.Time, h.Temp.Celsius, h.Condition.Text, h.Icon.Value))
                .ToList(),
            r.Daily
                .Select(d => new DailyDto(d.Date, d.Min.Celsius, d.Max.Celsius, d.Condition.Text, d.Icon.Value))
                .ToList());
}
