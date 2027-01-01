using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RunUp.Models;
using RunUp.Services;

namespace RunUp.Controllers;

public class HomeController(IHomeService home) : Controller
{
    public async Task<IActionResult> Index()
    {
        return View(await home.GetHomeAsync());
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
