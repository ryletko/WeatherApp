using FluentAssertions;
using WeatherApp.Domain.Weather;
using Xunit;

namespace WeatherApp.Domain.Tests.Weather;

public class LocationTests
{
    [Fact]
    public void Creates_location_with_valid_coordinates()
    {
        var loc = new Location(55.75, 37.61);
        loc.Latitude.Should().Be(55.75);
        loc.Longitude.Should().Be(37.61);
    }

    [Theory]
    [InlineData(-90.01, 0)]
    [InlineData( 90.01, 0)]
    [InlineData(0, -180.01)]
    [InlineData(0,  180.01)]
    public void Throws_when_coordinates_out_of_range(double lat, double lon)
    {
        var act = () => new Location(lat, lon);
        act.Should().Throw<ArgumentOutOfRangeException>();
    }
}
