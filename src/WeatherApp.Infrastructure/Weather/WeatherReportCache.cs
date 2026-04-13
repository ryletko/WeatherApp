using System.Collections.Concurrent;
using Microsoft.Extensions.Caching.Memory;
using WeatherApp.Domain.Abstractions;
using WeatherApp.Domain.Weather;

namespace WeatherApp.Infrastructure.Weather;

public sealed class WeatherReportCache
{
    private readonly IMemoryCache _cache;
    private readonly TimeSpan _ttl;
    private readonly ConcurrentDictionary<string, Lazy<Task<Result<WeatherReport>>>> _inflight = new();

    public WeatherReportCache(IMemoryCache cache, TimeSpan ttl)
    {
        _cache = cache;
        _ttl = ttl;
    }

    public async Task<Result<WeatherReport>> GetOrFetchAsync(
        string key,
        Func<CancellationToken, Task<Result<WeatherReport>>> fetcher,
        CancellationToken ct)
    {
        if (_cache.TryGetValue(key, out WeatherReport? cached) && cached is not null)
            return Result<WeatherReport>.Ok(cached);

        var lazy = _inflight.GetOrAdd(key, k => new Lazy<Task<Result<WeatherReport>>>(
            () => FetchAndStoreAsync(k, fetcher)));

        // Another caller may have populated the cache between our first miss and GetOrAdd.
        if (_cache.TryGetValue(key, out WeatherReport? raced) && raced is not null)
            return Result<WeatherReport>.Ok(raced);

        return await lazy.Value.WaitAsync(ct);
    }

    private async Task<Result<WeatherReport>> FetchAndStoreAsync(
        string key,
        Func<CancellationToken, Task<Result<WeatherReport>>> fetcher)
    {
        try
        {
            var result = await fetcher(CancellationToken.None);
            if (result.IsSuccess)
                _cache.Set(key, result.Value, _ttl);
            return result;
        }
        finally
        {
            _inflight.TryRemove(key, out _);
        }
    }
}
