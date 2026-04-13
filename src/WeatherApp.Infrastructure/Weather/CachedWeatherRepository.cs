using WeatherApp.Domain.Abstractions;
using WeatherApp.Domain.Weather;

namespace WeatherApp.Infrastructure.Weather;

public sealed class CachedWeatherRepository : IWeatherRepository
{
    private readonly IWeatherApiGateway _gateway;
    private readonly WeatherReportCache _cache;

    public CachedWeatherRepository(IWeatherApiGateway gateway, WeatherReportCache cache)
    {
        _gateway = gateway;
        _cache = cache;
    }

    public Task<Result<WeatherReport>> GetAsync(City city, CancellationToken ct)
    {
        var key = FormattableString.Invariant(
            $"weather::{city.Location.Latitude},{city.Location.Longitude}");
        return _cache.GetOrFetchAsync(key, c => _gateway.GetWeatherAsync(city, c), ct);
    }
}
