using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using Polly;
using WeatherApp.Application.Abstractions;
using WeatherApp.Domain.Abstractions;
using WeatherApp.Infrastructure.Weather;

namespace WeatherApp.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<WeatherApiOptions>()
                .Bind(configuration.GetSection(WeatherApiOptions.SectionName))
                .ValidateDataAnnotations()
                .ValidateOnStart();

        services.AddMemoryCache();
        services.AddSingleton<IClock, SystemClock>();

        services.AddHttpClient<IWeatherApiGateway, WeatherApiClient>((sp, http) =>
                {
                    var opts = sp.GetRequiredService<IOptions<WeatherApiOptions>>().Value;
                    http.BaseAddress = new Uri(opts.BaseUrl);
                })
                .AddStandardResilienceHandler(opts =>
                {
                    opts.AttemptTimeout.Timeout      = TimeSpan.FromSeconds(5);
                    opts.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(20);

                    opts.Retry.MaxRetryAttempts      = 3;
                    opts.Retry.BackoffType           = DelayBackoffType.Exponential;
                    opts.Retry.UseJitter             = true;
                    opts.Retry.Delay                 = TimeSpan.FromMilliseconds(200);

                    opts.CircuitBreaker.FailureRatio      = 0.5;
                    opts.CircuitBreaker.MinimumThroughput = 5;
                    opts.CircuitBreaker.SamplingDuration  = TimeSpan.FromSeconds(30);
                    opts.CircuitBreaker.BreakDuration     = TimeSpan.FromSeconds(30);
                });

        services.AddSingleton(sp =>
            new WeatherReportCache(
                sp.GetRequiredService<Microsoft.Extensions.Caching.Memory.IMemoryCache>(),
                TimeSpan.FromSeconds(60)));

        services.AddScoped<IWeatherRepository, CachedWeatherRepository>();

        return services;
    }
}
