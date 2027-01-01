using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RunUp.Models;
using RunUp.Services;

namespace RunUp.Controllers
{
    public class ResultsController(IResultsService results, UserManager<IdentityUser> userManager) : Controller
    {
        public async Task<IActionResult> Index()
        {
            return View(await results.GetFinishedDistancesAsync());
        }

        public async Task<IActionResult> Details(int id, Sex? sex, string? category, string? search)
        {
            var model = await results.GetResultsAsync(id, sex, category, search, userManager.GetUserId(User));
            if (model == null)
                return NotFound();

            return View(model);
        }
    }
}
