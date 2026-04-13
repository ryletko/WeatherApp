using System.Text.Json.Serialization;

namespace WeatherApp.Infrastructure.Weather.Dto;

public sealed class ForecastJsonDto
{
    [JsonPropertyName("forecast")] public ForecastBlock? Forecast { get; set; }

    public sealed class ForecastBlock
    {
        [JsonPropertyName("forecastday")]
        public List<ForecastDay> ForecastDay { get; set; } = new();
    }

    public sealed class ForecastDay
    {
        [JsonPropertyName("date")] public string? Date { get; set; }
        [JsonPropertyName("day")]  public DayBlock? Day { get; set; }
        [JsonPropertyName("hour")] public List<HourBlock> Hour { get; set; } = new();
    }

    public sealed class DayBlock
    {
        [JsonPropertyName("mintemp_c")] public double MinTempC { get; set; }
        [JsonPropertyName("maxtemp_c")] public double MaxTempC { get; set; }
        [JsonPropertyName("condition")] public ConditionJsonDto? Condition { get; set; }
    }

    public sealed class HourBlock
    {
        [JsonPropertyName("time")]      public string? Time { get; set; }
        [JsonPropertyName("temp_c")]    public double TempC { get; set; }
        [JsonPropertyName("condition")] public ConditionJsonDto? Condition { get; set; }
    }
}
