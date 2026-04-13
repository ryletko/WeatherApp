using FluentAssertions;
using WeatherApp.Domain.Weather;
using Xunit;

namespace WeatherApp.Domain.Tests.Weather;

public class HumidityTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(50)]
    [InlineData(100)]
    public void Accepts_values_in_range(int p) =>
        new Humidity(p).Percent.Should().Be(p);

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void Throws_when_out_of_range(int p)
    {
        var act = () => new Humidity(p);
        act.Should().Throw<ArgumentOutOfRangeException>();
    }
}
