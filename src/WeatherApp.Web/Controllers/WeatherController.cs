using MediatR;
using Microsoft.AspNetCore.Mvc;
using WeatherApp.Application.Weather.GetWeather;
using WeatherApp.Domain.Abstractions;
using WeatherApp.Web.Models;

namespace WeatherApp.Web.Controllers;

[ApiController]
[Route("api/weather")]
public sealed class WeatherController : ControllerBase
{
    private readonly IMediator _mediator;
    public WeatherController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetWeatherQuery(), ct);
        return result.Match<IActionResult>(
            onSuccess: Ok,
            onFailure: ToErrorResult);
    }

    private IActionResult ToErrorResult(WeatherError error)
    {
        var (status, code, msg) = error switch
        {
            WeatherError.ServiceUnavailable =>
                (StatusCodes.Status503ServiceUnavailable, "ServiceUnavailable",
                 "Погодный сервис временно недоступен, попробуйте позже"),
            WeatherError.NetworkError =>
                (StatusCodes.Status503ServiceUnavailable, "NetworkError",
                 "Не удалось получить данные. Проверьте подключение и попробуйте снова"),
            WeatherError.InvalidResponse =>
                (StatusCodes.Status502BadGateway, "InvalidResponse",
                 "Некорректный ответ от сервиса погоды"),
            _ => (StatusCodes.Status500InternalServerError, "Unknown",
                  "Произошла ошибка")
        };
        return StatusCode(status, new ErrorDto(code, msg));
    }
}
