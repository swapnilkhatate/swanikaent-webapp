using Microsoft.AspNetCore.Mvc;
using SwanikaRangoliWebApp.Models;

namespace SwanikaRangoliWebApp.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Products()
    {
        var products = new List<RangoliProduct>
        {
            new() { Id = 1, Name = "Classic Flower Rangoli", Price = 299 },
            new() { Id = 2, Name = "Diwali Special Rangoli", Price = 499 }
        };

        return View(products);
    }
}
