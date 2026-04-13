using System.ComponentModel.DataAnnotations;

namespace WeatherApp.Infrastructure.Weather;

public sealed class WeatherApiOptions
{
    public const string SectionName = "WeatherApi";

    [Required, Url]
    public required string BaseUrl { get; init; }

    [Required, MinLength(1)]
    public required string ApiKey { get; init; }
}
