using FluentAssertions;
using NSubstitute;
using WeatherApp.Application.Abstractions;
using WeatherApp.Application.Weather.GetWeather;
using WeatherApp.Domain.Abstractions;
using WeatherApp.Domain.Weather;
using Xunit;

namespace WeatherApp.Application.Tests.Weather.GetWeather;

public class GetWeatherQueryHandlerTests
{
    private readonly IWeatherRepository _repo = Substitute.For<IWeatherRepository>();
    private readonly IClock _clock = Substitute.For<IClock>();

    private GetWeatherQueryHandler CreateSut() => new(_repo, _clock);

    [Fact]
    public async Task Returns_failure_when_repository_fails()
    {
        _repo.GetAsync(City.Moscow, Arg.Any<CancellationToken>())
             .Returns(Result<WeatherReport>.Fail(WeatherError.ServiceUnavailable));

        var result = await CreateSut().Handle(new GetWeatherQuery(), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(WeatherError.ServiceUnavailable);
    }

    [Fact]
    public async Task Maps_report_and_filters_hourly_when_repository_succeeds()
    {
        // UTC 07:30 == Moscow 10:30 (UTC+3, no DST in Russia).
        _clock.UtcNow.Returns(new DateTimeOffset(2026, 04, 12, 7, 30, 0, TimeSpan.Zero));

        var moscow = TimeSpan.FromHours(3);
        var hours = new List<HourlyForecast>();
        for (int h = 0; h < 24; h++)
            hours.Add(new(new DateTimeOffset(2026, 04, 12, h, 0, 0, moscow),
                new Temperature(h), new Condition("c"), new IconUrl("//i")));
        for (int h = 0; h < 24; h++)
            hours.Add(new(new DateTimeOffset(2026, 04, 13, h, 0, 0, moscow),
                new Temperature(h), new Condition("c"), new IconUrl("//i")));

        var report = new WeatherReport(
            new CurrentWeather(
                new Temperature(4.2), new Condition("Cloudy"), new IconUrl("//i"),
                new Humidity(78), new WindSpeed(12.5)),
            hours,
            new[]
            {
                new DailyForecast(new DateOnly(2026, 04, 12), new Temperature(1), new Temperature(6), new Condition("c"), new IconUrl("//i")),
                new DailyForecast(new DateOnly(2026, 04, 13), new Temperature(2), new Temperature(7), new Condition("c"), new IconUrl("//i")),
                new DailyForecast(new DateOnly(2026, 04, 14), new Temperature(3), new Temperature(8), new Condition("c"), new IconUrl("//i")),
            });

        _repo.GetAsync(City.Moscow, Arg.Any<CancellationToken>())
             .Returns(Result<WeatherReport>.Ok(report));

        var result = await CreateSut().Handle(new GetWeatherQuery(), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Current.TempC.Should().Be(4.2);
        result.Value.Current.Humidity.Should().Be(78);
        result.Value.Current.WindKph.Should().Be(12.5);
        result.Value.Current.IconUrl.Should().Be("https://i");
        result.Value.Hourly.Should().HaveCount(13 + 24);
        result.Value.Daily.Should().HaveCount(3);
        result.Value.Daily[0].MinC.Should().Be(1);
        result.Value.Daily[0].MaxC.Should().Be(6);
    }
}
