# WeatherApp

ASP.NET Core MVC приложение, которое показывает текущую погоду, почасовой прогноз на сегодня+завтра и ежедневный прогноз на 3 дня для Москвы. Источник данных — [WeatherAPI.com](https://www.weatherapi.com/).

Архитектура: Clean Architecture (Domain / Application / Infrastructure / Web), MediatR для CQRS, типизированный `HttpClient` с Polly (retry + circuit breaker + timeout), in-memory кэш с single-flight, jQuery + Bootstrap 3 на фронте.

## Требования

- .NET 10 SDK
- API-ключ WeatherAPI.com (бесплатный тариф подходит — зарегистрироваться на https://www.weatherapi.com/)

## Настройка API-ключа

Ключ **не хранится в репозитории**. Перед первым запуском нужно положить его в User Secrets:

```bash
cd src/WeatherApp.Web
dotnet user-secrets set "WeatherApi:ApiKey" "YOUR_API_KEY_HERE"
```

Альтернатива — переменная окружения:

```bash
# bash / zsh
export WeatherApi__ApiKey=YOUR_API_KEY_HERE

# PowerShell
$env:WeatherApi__ApiKey = "YOUR_API_KEY_HERE"
```

## Запуск

```bash
dotnet run --project src/WeatherApp.Web
```

## Тесты

```bash
dotnet test
```
