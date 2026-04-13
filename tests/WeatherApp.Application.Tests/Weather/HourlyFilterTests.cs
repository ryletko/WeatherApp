using FluentAssertions;
using WeatherApp.Application.Weather;
using WeatherApp.Domain.Weather;
using Xunit;

namespace WeatherApp.Application.Tests.Weather;

public class HourlyFilterTests
{
    private static readonly TimeSpan MoscowOffset = TimeSpan.FromHours(3);

    private static HourlyForecast H(DateTimeOffset t) => new(t, new Temperature(0), new Condition("c"), default);

    private static DateTimeOffset At(int year, int month, int day, int hour, int minute = 0) =>
        new(year, month, day, hour, minute, 0, MoscowOffset);

    [Fact]
    public void Returns_remaining_hours_today_and_all_hours_tomorrow()
    {
        var now = At(2026, 04, 12, 10, 30);
        var hours = new List<HourlyForecast>();
        for (int h = 0; h < 24; h++) hours.Add(H(At(2026, 04, 12, h)));
        for (int h = 0; h < 24; h++) hours.Add(H(At(2026, 04, 13, h)));

        var result = HourlyFilter.Filter(hours, now).ToList();

        result.Should().HaveCount(13 + 24);
        result.First().Time.Should().Be(At(2026, 04, 12, 11));
        result.Last().Time.Should().Be(At(2026, 04, 13, 23));
    }

    [Fact]
    public void Filters_out_all_today_hours_when_now_is_end_of_day()
    {
        var now = At(2026, 04, 12, 23, 30);
        var hours = new List<HourlyForecast>();
        for (int h = 0; h < 24; h++) hours.Add(H(At(2026, 04, 12, h)));
        for (int h = 0; h < 24; h++) hours.Add(H(At(2026, 04, 13, h)));

        var result = HourlyFilter.Filter(hours, now).ToList();

        result.Should().HaveCount(24);
        result.Should().OnlyContain(x => x.Time.Date == new DateTime(2026, 04, 13));
    }

    [Fact]
    public void Excludes_hours_beyond_tomorrow()
    {
        var now = At(2026, 04, 12, 10);
        var hours = new List<HourlyForecast>
        {
            H(At(2026, 04, 12, 11)),
            H(At(2026, 04, 13, 12)),
            H(At(2026, 04, 14, 12))
        };

        var result = HourlyFilter.Filter(hours, now).ToList();

        result.Should().HaveCount(2);
        result.Should().NotContain(x => x.Time.Date == new DateTime(2026, 04, 14));
    }
}
