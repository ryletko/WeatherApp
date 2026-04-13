using WeatherApp.Application.Abstractions;

namespace WeatherApp.Infrastructure;

public sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
