using FluentAssertions;
using WeatherApp.Domain.Weather;
using Xunit;

namespace WeatherApp.Domain.Tests.Weather;

public class WindSpeedTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(12.5)]
    [InlineData(500)]
    public void Accepts_values_in_range(double kph) =>
        new WindSpeed(kph).Kph.Should().Be(kph);

    [Theory]
    [InlineData(-0.01)]
    [InlineData(500.01)]
    public void Throws_when_out_of_range(double kph)
    {
        var act = () => new WindSpeed(kph);
        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void Throws_on_non_finite(double kph)
    {
        var act = () => new WindSpeed(kph);
        act.Should().Throw<ArgumentException>();
    }
}
