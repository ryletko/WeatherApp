using System.Net;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Polly.CircuitBreaker;
using RichardSzalay.MockHttp;
using WeatherApp.Domain.Abstractions;
using WeatherApp.Domain.Weather;
using WeatherApp.Infrastructure.Weather;
using Xunit;

namespace WeatherApp.Infrastructure.Tests.Weather;

public class WeatherApiClientTests
{
    private const string BaseUrl = "http://api.weatherapi.com/v1/";
    private const string ApiKey = "TEST_KEY";

    private const string ValidCurrentJson =
        "{\"current\":{\"temp_c\":4.2,\"humidity\":78,\"wind_kph\":12.5,\"condition\":{\"text\":\"Cloudy\",\"icon\":\"//x/icon.png\"}}}";

    private const string ValidForecastJson =
        "{\"forecast\":{\"forecastday\":[{\"date\":\"2026-04-12\",\"day\":{\"mintemp_c\":1,\"maxtemp_c\":6,\"condition\":{\"text\":\"Cloudy\",\"icon\":\"//x/d.png\"}},\"hour\":[{\"time\":\"2026-04-12 00:00\",\"temp_c\":3,\"condition\":{\"text\":\"Cloudy\",\"icon\":\"//x/h.png\"}}]}]}}";

    private static WeatherApiClient CreateSut(MockHttpMessageHandler handler, string apiKey = ApiKey)
    {
        var http = handler.ToHttpClient();
        http.BaseAddress = new Uri(BaseUrl);
        var options = Options.Create(new WeatherApiOptions { BaseUrl = BaseUrl, ApiKey = apiKey });
        return new WeatherApiClient(http, options, NullLogger<WeatherApiClient>.Instance);
    }

    [Fact]
    public async Task Returns_success_when_both_endpoints_return_valid_json()
    {
        var handler = new MockHttpMessageHandler();
        handler.When($"{BaseUrl}current.json").Respond("application/json", ValidCurrentJson);
        handler.When($"{BaseUrl}forecast.json").Respond("application/json", ValidForecastJson);

        var sut = CreateSut(handler);
        var result = await sut.GetWeatherAsync(City.Moscow, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Current.Temp.Celsius.Should().Be(4.2);
        result.Value.Daily.Should().HaveCount(1);
    }

    [Fact]
    public async Task Returns_NetworkError_on_5xx()
    {
        var handler = new MockHttpMessageHandler();
        handler.When("*").Respond(HttpStatusCode.InternalServerError);

        var sut = CreateSut(handler);
        var result = await sut.GetWeatherAsync(City.Moscow, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(WeatherError.NetworkError);
    }

    [Fact]
    public async Task Returns_InvalidResponse_on_malformed_json()
    {
        var handler = new MockHttpMessageHandler();
        handler.When("*").Respond("application/json", "{ this is not json");

        var sut = CreateSut(handler);
        var result = await sut.GetWeatherAsync(City.Moscow, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(WeatherError.InvalidResponse);
    }

    [Fact]
    public async Task Returns_ServiceUnavailable_when_circuit_breaker_is_open()
    {
        var handler = new MockHttpMessageHandler();
        handler.When("*").Throw(new BrokenCircuitException("open"));

        var sut = CreateSut(handler);
        var result = await sut.GetWeatherAsync(City.Moscow, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(WeatherError.ServiceUnavailable);
    }

    [Fact]
    public async Task Url_encodes_api_key_when_it_contains_special_characters()
    {
        var handler = new MockHttpMessageHandler();
        handler.Expect($"{BaseUrl}current.json")
               .WithQueryString("key", "a&b=c")
               .Respond("application/json", ValidCurrentJson);
        handler.Expect($"{BaseUrl}forecast.json")
               .WithQueryString("key", "a&b=c")
               .Respond("application/json", ValidForecastJson);

        var sut = CreateSut(handler, apiKey: "a&b=c");
        var result = await sut.GetWeatherAsync(City.Moscow, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        handler.VerifyNoOutstandingExpectation();
    }
}
