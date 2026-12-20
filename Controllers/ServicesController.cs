using Microsoft.AspNetCore.Mvc;

namespace ELVORA.Controllers;

public class ServicesController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
