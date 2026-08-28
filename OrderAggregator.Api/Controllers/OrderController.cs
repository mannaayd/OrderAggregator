using Microsoft.AspNetCore.Mvc;

namespace OrderAggregator.Api.Controllers;

public class OrderController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}