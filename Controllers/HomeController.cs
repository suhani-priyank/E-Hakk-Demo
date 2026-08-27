using Microsoft.AspNetCore.Mvc;

namespace E_Hakk_Backend.Controllers;

public class HomeController : Controller
{
    [HttpGet]
    public IActionResult Index() => Ok(new
    {
        name = "E-Hakk Backend",
        status = "Running",
        swagger = "/swagger"
    });
}
