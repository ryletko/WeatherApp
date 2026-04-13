namespace WeatherApp.Domain.Weather;

public readonly record struct IconUrl
{
    private readonly string? _value;

    public string Value => _value ?? "";

    public IconUrl(string? value)
    {
        _value = string.IsNullOrEmpty(value)
            ? ""
            : value.StartsWith("//")
                ? $"https:{value}"
                : value;
    }

    public static readonly IconUrl Empty = new("");

    public override string ToString() => Value;
}
