using FluentAssertions;
using Microsoft.Extensions.Caching.Memory;
using NSubstitute;
using WeatherApp.Domain.Abstractions;
using WeatherApp.Domain.Weather;
using WeatherApp.Infrastructure.Weather;
using Xunit;

namespace WeatherApp.Infrastructure.Tests.Weather;

public class CachedWeatherRepositoryTests
{
    private static WeatherReport SampleReport() =>
        new(new CurrentWeather(new Temperature(1), new Condition("c"), new IconUrl("//i"), new Humidity(50), new WindSpeed(10)),
            Array.Empty<HourlyForecast>(),
            Array.Empty<DailyForecast>());

    private static (CachedWeatherRepository Sut, IWeatherApiGateway Gateway) CreateSut()
    {
        var gateway = Substitute.For<IWeatherApiGateway>();
        var cache = new WeatherReportCache(new MemoryCache(new MemoryCacheOptions()), TimeSpan.FromSeconds(60));
        var repo = new CachedWeatherRepository(gateway, cache);
        return (repo, gateway);
    }

    [Fact]
    public async Task Caches_successful_response_and_returns_from_cache()
    {
        var (sut, gw) = CreateSut();
        gw.GetWeatherAsync(Arg.Any<City>(), Arg.Any<CancellationToken>())
          .Returns(Result<WeatherReport>.Ok(SampleReport()));

        await sut.GetAsync(City.Moscow, CancellationToken.None);
        await sut.GetAsync(City.Moscow, CancellationToken.None);

        await gw.Received(1).GetWeatherAsync(Arg.Any<City>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Does_not_cache_failures()
    {
        var (sut, gw) = CreateSut();
        gw.GetWeatherAsync(Arg.Any<City>(), Arg.Any<CancellationToken>())
          .Returns(Result<WeatherReport>.Fail(WeatherError.NetworkError));

        await sut.GetAsync(City.Moscow, CancellationToken.None);
        await sut.GetAsync(City.Moscow, CancellationToken.None);

        await gw.Received(2).GetWeatherAsync(Arg.Any<City>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Single_flight_collapses_concurrent_calls_into_one_fetch()
    {
        var (sut, gw) = CreateSut();
        var gate = new TaskCompletionSource<Result<WeatherReport>>();
        gw.GetWeatherAsync(Arg.Any<City>(), Arg.Any<CancellationToken>())
          .Returns(_ => gate.Task);

        var tasks = Enumerable.Range(0, 10)
            .Select(_ => sut.GetAsync(City.Moscow, CancellationToken.None))
            .ToArray();

        gate.SetResult(Result<WeatherReport>.Ok(SampleReport()));
        await Task.WhenAll(tasks);

        await gw.Received(1).GetWeatherAsync(Arg.Any<City>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Cancellation_by_one_caller_does_not_cancel_shared_fetch()
    {
        var (sut, gw) = CreateSut();
        var gate = new TaskCompletionSource<Result<WeatherReport>>();
        gw.GetWeatherAsync(Arg.Any<City>(), Arg.Any<CancellationToken>())
          .Returns(_ => gate.Task);

        using var cts = new CancellationTokenSource();
        var cancelled = sut.GetAsync(City.Moscow, cts.Token);
        var survivor  = sut.GetAsync(City.Moscow, CancellationToken.None);

        cts.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => cancelled);

        gate.SetResult(Result<WeatherReport>.Ok(SampleReport()));
        var result = await survivor;

        result.IsSuccess.Should().BeTrue();
        await gw.Received(1).GetWeatherAsync(Arg.Any<City>(), Arg.Any<CancellationToken>());
    }
}
