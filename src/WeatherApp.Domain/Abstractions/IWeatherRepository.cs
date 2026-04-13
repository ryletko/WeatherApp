using WeatherApp.Domain.Weather;

namespace WeatherApp.Domain.Abstractions;

public interface IWeatherRepository
{
    Task<Result<WeatherReport>> GetAsync(City city, CancellationToken ct);
}
