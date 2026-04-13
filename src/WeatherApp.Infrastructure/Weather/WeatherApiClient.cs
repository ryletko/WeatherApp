using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly.CircuitBreaker;
using Polly.Timeout;
using WeatherApp.Domain.Abstractions;
using WeatherApp.Domain.Weather;
using WeatherApp.Infrastructure.Weather.Dto;

namespace WeatherApp.Infrastructure.Weather;

public interface IWeatherApiGateway
{
    Task<Result<WeatherReport>> GetWeatherAsync(City city, CancellationToken ct);
}

public sealed class WeatherApiClient : IWeatherApiGateway
{
    private readonly HttpClient _http;
    private readonly WeatherApiOptions _options;
    private readonly ILogger<WeatherApiClient> _log;

    public WeatherApiClient(HttpClient http, IOptions<WeatherApiOptions> options, ILogger<WeatherApiClient> log)
    {
        _http = http;
        _options = options.Value;
        _log = log;
    }

    public async Task<Result<WeatherReport>> GetWeatherAsync(City city, CancellationToken ct)
    {
        try
        {
            var q = Uri.EscapeDataString(
                FormattableString.Invariant($"{city.Location.Latitude},{city.Location.Longitude}"));
            var key = Uri.EscapeDataString(_options.ApiKey);

            var currentTask  = _http.GetFromJsonAsync<CurrentJsonDto>(
                $"current.json?key={key}&q={q}", ct);
            var forecastTask = _http.GetFromJsonAsync<ForecastJsonDto>(
                $"forecast.json?key={key}&q={q}&days=3", ct);

            await Task.WhenAll(currentTask, forecastTask);

            var current  = await currentTask  ?? throw new JsonException("Empty current payload");
            var forecast = await forecastTask ?? throw new JsonException("Empty forecast payload");

            var currentWeather = Mapping.ToCurrent(current);
            var (hourly, daily) = Mapping.ToForecast(forecast, city.TimeZone);

            return Result<WeatherReport>.Ok(new WeatherReport(currentWeather, hourly, daily));
        }
        catch (BrokenCircuitException ex)
        {
            _log.LogWarning(ex, "Weather API circuit is open");
            return Result<WeatherReport>.Fail(WeatherError.ServiceUnavailable);
        }
        catch (TimeoutRejectedException ex)
        {
            _log.LogWarning(ex, "Weather API request timed out");
            return Result<WeatherReport>.Fail(WeatherError.NetworkError);
        }
        catch (HttpRequestException ex)
        {
            _log.LogWarning(ex, "Weather API HTTP request failed");
            return Result<WeatherReport>.Fail(WeatherError.NetworkError);
        }
        catch (TaskCanceledException ex) when (!ct.IsCancellationRequested)
        {
            _log.LogWarning(ex, "Weather API request cancelled by resilience pipeline");
            return Result<WeatherReport>.Fail(WeatherError.NetworkError);
        }
        catch (JsonException ex)
        {
            _log.LogWarning(ex, "Weather API returned malformed JSON");
            return Result<WeatherReport>.Fail(WeatherError.InvalidResponse);
        }
        catch (InvalidOperationException ex)
        {
            _log.LogWarning(ex, "Weather API returned an incomplete payload");
            return Result<WeatherReport>.Fail(WeatherError.InvalidResponse);
        }
        catch (ArgumentException ex)
        {
            // Domain value-object validation (temperature/humidity/wind range, etc.)
            _log.LogWarning(ex, "Weather API returned values outside plausible domain ranges");
            return Result<WeatherReport>.Fail(WeatherError.InvalidResponse);
        }
    }
}
