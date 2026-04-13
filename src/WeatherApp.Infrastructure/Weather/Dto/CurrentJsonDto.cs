using System.Text.Json.Serialization;

namespace WeatherApp.Infrastructure.Weather.Dto;

public sealed class CurrentJsonDto
{
    [JsonPropertyName("current")]
    public CurrentBlock? Current { get; set; }

    public sealed class CurrentBlock
    {
        [JsonPropertyName("temp_c")]    public double TempC { get; set; }
        [JsonPropertyName("humidity")]  public int Humidity { get; set; }
        [JsonPropertyName("wind_kph")]  public double WindKph { get; set; }
        [JsonPropertyName("condition")] public ConditionJsonDto? Condition { get; set; }
    }
}
