using Microsoft.AspNetCore.Mvc;
using WeatherApp.Domain.Weather;

namespace WeatherApp.Web.Controllers;

public sealed class HomeController : Controller
{
    public IActionResult Index()
    {
        ViewData["CityName"] = City.Default.Name;
        return View();
    }

    [Route("Home/Error")]
    public IActionResult Error() => View();
}
