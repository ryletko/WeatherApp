using FluentAssertions;
using WeatherApp.Domain.Weather;
using Xunit;

namespace WeatherApp.Domain.Tests.Weather;

public class IconUrlTests
{
    [Fact]
    public void Normalizes_protocol_relative_url_to_https()
    {
        new IconUrl("//cdn.example/x.png").Value.Should().Be("https://cdn.example/x.png");
    }

    [Fact]
    public void Preserves_absolute_url_unchanged()
    {
        new IconUrl("https://cdn.example/x.png").Value.Should().Be("https://cdn.example/x.png");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Empty_or_null_becomes_empty_string(string? input)
    {
        new IconUrl(input).Value.Should().BeEmpty();
    }

    [Fact]
    public void Default_struct_value_exposes_empty_string()
    {
        default(IconUrl).Value.Should().BeEmpty();
    }

    [Fact]
    public void Empty_constant_is_empty()
    {
        IconUrl.Empty.Value.Should().BeEmpty();
    }
}
