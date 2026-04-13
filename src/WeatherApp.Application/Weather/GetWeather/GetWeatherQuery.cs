using MediatR;
using WeatherApp.Domain.Abstractions;

namespace WeatherApp.Application.Weather.GetWeather;

public sealed record GetWeatherQuery() : IRequest<Result<WeatherViewDto>>;
