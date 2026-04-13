using FluentAssertions;
using WeatherApp.Infrastructure.Weather;
using WeatherApp.Infrastructure.Weather.Dto;
using Xunit;

namespace WeatherApp.Infrastructure.Tests.Weather;

public class MappingTests
{
    private static readonly TimeZoneInfo MoscowTz = TimeZoneInfo.FindSystemTimeZoneById("Europe/Moscow");
    private static readonly TimeSpan MoscowOffset = TimeSpan.FromHours(3);

    private static CurrentJsonDto SampleCurrentDto() => new()
    {
        Current = new()
        {
            TempC = 4.2, Humidity = 78, WindKph = 12.5,
            Condition = new() { Text = "Cloudy", Icon = "//example/icon.png" }
        }
    };

    private static ForecastJsonDto SampleForecastDto() => new()
    {
        Forecast = new()
        {
            ForecastDay =
            {
                new()
                {
                    Date = "2026-04-12",
                    Day = new() { MinTempC = 1, MaxTempC = 6, Condition = new() { Text = "Cloudy", Icon = "//d1.png" } },
                    Hour =
                    {
                        new() { Time = "2026-04-12 00:00", TempC = 3.0, Condition = new() { Text = "Cloudy", Icon = "//h1.png" } },
                        new() { Time = "2026-04-12 12:00", TempC = 5.5, Condition = new() { Text = "Sunny",  Icon = "//h2.png" } },
                    }
                },
                new()
                {
                    Date = "2026-04-13",
                    Day = new() { MinTempC = 2, MaxTempC = 7, Condition = new() { Text = "Rain", Icon = "//d2.png" } },
                    Hour =
                    {
                        new() { Time = "2026-04-13 06:00", TempC = 4.0, Condition = new() { Text = "Rain", Icon = "//h3.png" } },
                    }
                },
                new()
                {
                    Date = "2026-04-14",
                    Day = new() { MinTempC = 3, MaxTempC = 8, Condition = new() { Text = "Clear", Icon = "//d3.png" } },
                    Hour = { }
                }
            }
        }
    };

    [Fact]
    public void Maps_current_dto_to_domain_value_objects()
    {
        var current = Mapping.ToCurrent(SampleCurrentDto());

        current.Temp.Celsius.Should().Be(4.2);
        current.Condition.Text.Should().Be("Cloudy");
        current.Icon.Value.Should().Be("https://example/icon.png");
        current.Humidity.Percent.Should().Be(78);
        current.Wind.Kph.Should().Be(12.5);
    }

    [Fact]
    public void Maps_forecast_to_hourly_across_multiple_days()
    {
        var (hourly, _) = Mapping.ToForecast(SampleForecastDto(), MoscowTz);

        hourly.Should().HaveCount(3);
        hourly[0].Time.Should().Be(new DateTimeOffset(2026, 04, 12, 0, 0, 0, MoscowOffset));
        hourly[1].Time.Should().Be(new DateTimeOffset(2026, 04, 12, 12, 0, 0, MoscowOffset));
        hourly[2].Time.Should().Be(new DateTimeOffset(2026, 04, 13, 6, 0, 0, MoscowOffset));
        hourly[1].Temp.Celsius.Should().Be(5.5);
    }

    [Fact]
    public void Maps_forecast_to_all_three_days_with_min_max()
    {
        var (_, daily) = Mapping.ToForecast(SampleForecastDto(), MoscowTz);

        daily.Should().HaveCount(3);
        daily[0].Date.Should().Be(new DateOnly(2026, 04, 12));
        daily[0].Min.Celsius.Should().Be(1);
        daily[0].Max.Celsius.Should().Be(6);
        daily[1].Date.Should().Be(new DateOnly(2026, 04, 13));
        daily[2].Date.Should().Be(new DateOnly(2026, 04, 14));
    }

    [Fact]
    public void Hourly_times_carry_target_timezone_offset()
    {
        var (hourly, _) = Mapping.ToForecast(SampleForecastDto(), MoscowTz);
        hourly.Should().OnlyContain(h => h.Time.Offset == MoscowOffset);
    }

    [Fact]
    public void Normalizes_protocol_relative_icon_urls()
    {
        var (hourly, daily) = Mapping.ToForecast(SampleForecastDto(), MoscowTz);
        hourly.Should().OnlyContain(h => h.Icon.Value.StartsWith("https:"));
        daily.Should().OnlyContain(d => d.Icon.Value.StartsWith("https:"));
    }

    [Fact]
    public void Missing_condition_throws_invalid_response()
    {
        var dto = new CurrentJsonDto
        {
            Current = new() { TempC = 0, Humidity = 0, WindKph = 0, Condition = null }
        };

        var act = () => Mapping.ToCurrent(dto);
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Empty_condition_text_throws_domain_validation()
    {
        var dto = new CurrentJsonDto
        {
            Current = new()
            {
                TempC = 0, Humidity = 0, WindKph = 0,
                Condition = new() { Text = "", Icon = "" }
            }
        };

        var act = () => Mapping.ToCurrent(dto);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Propagates_domain_validation_failure_for_out_of_range_temperature()
    {
        var dto = new CurrentJsonDto
        {
            Current = new()
            {
                TempC = 999, Humidity = 50, WindKph = 10,
                Condition = new() { Text = "Cloudy", Icon = "//i" }
            }
        };

        var act = () => Mapping.ToCurrent(dto);
        act.Should().Throw<ArgumentOutOfRangeException>();
    }
}
