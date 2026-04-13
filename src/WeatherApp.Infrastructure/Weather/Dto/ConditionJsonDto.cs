using System.Text.Json.Serialization;

namespace WeatherApp.Infrastructure.Weather.Dto;

public sealed class ConditionJsonDto
{
    [JsonPropertyName("text")] public required string Text { get; set; }
    [JsonPropertyName("icon")] public required string Icon { get; set; }
}
