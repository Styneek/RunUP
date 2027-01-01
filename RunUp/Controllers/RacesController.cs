using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RunUp.Models;
using RunUp.Services;

namespace RunUp.Controllers
{
    public class RacesController(IRaceService races) : Controller
    {
        public async Task<IActionResult> Index(string? search, string? city, string? sort)
        {
            ViewBag.Cities = await races.GetCitiesAsync();
            ViewBag.Search = search;
            ViewBag.City = city;
            ViewBag.Sort = sort;

            return View(await races.GetRacesAsync(search, city, sort));
        }

        public async Task<IActionResult> Details(int id)
        {
            var model = await races.GetDetailsAsync(id);
            if (model == null)
                return NotFound();

            return View(model);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View(new Race { StartDate = DateTime.Today.AddMonths(1).AddHours(10) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("Name,City,District,StartDate,Description")] Race race)
        {
            if (!ModelState.IsValid)
                return View(race);

            await races.CreateAsync(race);
            return RedirectToAction("Race", "Admin", new { id = race.Id });
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var race = await races.GetAsync(id);
            if (race == null)
                return NotFound();

            return View(race);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,City,District,StartDate,Description")] Race race)
        {
            if (id != race.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(race);

            await races.UpdateAsync(race);
            return RedirectToAction("Race", "Admin", new { id = race.Id });
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var race = await races.GetWithDistancesAsync(id);
            if (race == null)
                return NotFound();

            return View(race);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!await races.DeleteAsync(id))
            {
                TempData["Error"] = "Nie można usunąć biegu, na który są zapisani uczestnicy.";
                return RedirectToAction(nameof(Delete), new { id });
            }

            return RedirectToAction("Races", "Admin");
        }
    }
}
