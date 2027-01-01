using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RunUp.Services;

namespace RunUp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController(IStatsService stats, IOrganizerService organizer) : Controller
    {
        public async Task<IActionResult> Index()
        {
            return View(await stats.GetDashboardAsync());
        }

        public async Task<IActionResult> Races(string? search, string? status)
        {
            ViewBag.Search = search;
            ViewBag.Status = status;
            return View(await organizer.GetRacesAsync(search, status));
        }

        public async Task<IActionResult> Race(int id)
        {
            var model = await organizer.GetRaceAsync(id);
            if (model == null)
                return NotFound();

            return View(model);
        }

        public async Task<IActionResult> Results()
        {
            return View(await organizer.GetResultsToFillAsync());
        }
    }
}
