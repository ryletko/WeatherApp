using FluentAssertions;
using WeatherApp.Domain.Weather;
using Xunit;

namespace WeatherApp.Domain.Tests.Weather;

public class CityTests
{
    [Fact]
    public void Creates_city_with_valid_arguments()
    {
        var loc = new Location(55.75, 37.61);
        var city = new City("test", loc, TimeZoneInfo.Utc);
        city.Name.Should().Be("test");
        city.Location.Should().Be(loc);
        city.TimeZone.Should().Be(TimeZoneInfo.Utc);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Throws_when_name_is_empty_or_whitespace(string name)
    {
        var act = () => new City(name, new Location(0, 0), TimeZoneInfo.Utc);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Throws_when_timezone_is_null()
    {
        var act = () => new City("test", new Location(0, 0), null!);
        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Moscow_constant_matches_expected_values()
    {
        City.Moscow.Name.Should().Be("Москва");
        City.Moscow.Location.Latitude.Should().BeApproximately(55.7558, 0.0001);
        City.Moscow.Location.Longitude.Should().BeApproximately(37.6173, 0.0001);
        City.Moscow.TimeZone.BaseUtcOffset.Should().Be(TimeSpan.FromHours(3));
    }

    [Fact]
    public void Default_city_is_Moscow()
    {
        City.Default.Should().Be(City.Moscow);
    }
}
