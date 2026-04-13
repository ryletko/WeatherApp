namespace WeatherApp.Domain.Weather;

public readonly record struct Condition
{
    public string Text { get; }

    public Condition(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Condition text must not be empty.", nameof(text));
        Text = text;
    }

    public override string ToString() => Text;
}
