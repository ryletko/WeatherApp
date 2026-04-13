using FluentAssertions;
using WeatherApp.Domain.Weather;
using Xunit;

namespace WeatherApp.Domain.Tests.Weather;

public class TemperatureTests
{
    [Fact]
    public void Creates_with_valid_celsius()
    {
        new Temperature(4.2).Celsius.Should().Be(4.2);
    }

    [Theory]
    [InlineData(-100)]
    [InlineData(0)]
    [InlineData(70)]
    public void Accepts_boundary_values(double c) =>
        new Temperature(c).Celsius.Should().Be(c);

    [Theory]
    [InlineData(-100.01)]
    [InlineData(70.01)]
    public void Throws_when_out_of_range(double c)
    {
        var act = () => new Temperature(c);
        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void Throws_on_non_finite(double c)
    {
        var act = () => new Temperature(c);
        act.Should().Throw<ArgumentException>();
    }
}
