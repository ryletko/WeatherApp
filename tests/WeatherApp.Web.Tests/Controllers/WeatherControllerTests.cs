using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using WeatherApp.Application.Weather.GetWeather;
using WeatherApp.Domain.Abstractions;
using WeatherApp.Web.Controllers;
using WeatherApp.Web.Models;
using Xunit;

namespace WeatherApp.Web.Tests.Controllers;

public class WeatherControllerTests
{
    private readonly IMediator _mediator = Substitute.For<IMediator>();
    private WeatherController CreateSut() => new(_mediator);

    [Fact]
    public async Task Returns_200_with_dto_on_success()
    {
        var dto = new WeatherViewDto(
            new CurrentDto(4.2, "Cloudy", "icon", 78, 12.5),
            Array.Empty<HourlyDto>(),
            Array.Empty<DailyDto>());
        _mediator.Send(Arg.Any<GetWeatherQuery>(), Arg.Any<CancellationToken>())
                 .Returns(Result<WeatherViewDto>.Ok(dto));

        var action = await CreateSut().Get(CancellationToken.None);

        var ok = action.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(dto);
    }

    [Theory]
    [InlineData(WeatherError.ServiceUnavailable, 503, "ServiceUnavailable")]
    [InlineData(WeatherError.NetworkError,       503, "NetworkError")]
    [InlineData(WeatherError.InvalidResponse,    502, "InvalidResponse")]
    public async Task Returns_mapped_status_code_with_error_on_failure(
        WeatherError error, int expectedStatus, string expectedCode)
    {
        _mediator.Send(Arg.Any<GetWeatherQuery>(), Arg.Any<CancellationToken>())
                 .Returns(Result<WeatherViewDto>.Fail(error));

        var action = await CreateSut().Get(CancellationToken.None);

        var status = action.Should().BeOfType<ObjectResult>().Subject;
        status.StatusCode.Should().Be(expectedStatus);
        var body = status.Value.Should().BeOfType<ErrorDto>().Subject;
        body.Error.Should().Be(expectedCode);
        body.Message.Should().NotBeNullOrEmpty();
    }
}
