using FluentAssertions;
using WeatherApp.Domain.Weather;
using Xunit;

namespace WeatherApp.Domain.Tests.Weather;

public class ConditionTests
{
    [Fact]
    public void Stores_non_empty_text()
    {
        new Condition("Cloudy").Text.Should().Be("Cloudy");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Rejects_null_or_whitespace(string? input)
    {
        var act = () => new Condition(input!);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Equal_when_text_matches()
    {
        (new Condition("Cloudy") == new Condition("Cloudy")).Should().BeTrue();
        new Condition("Cloudy").GetHashCode().Should().Be(new Condition("Cloudy").GetHashCode());
    }

    [Fact]
    public void Not_equal_when_text_differs()
    {
        (new Condition("Cloudy") == new Condition("Sunny")).Should().BeFalse();
    }
}
