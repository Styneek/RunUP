using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RunUp.Models;
using RunUp.Services;

namespace RunUp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DistancesController(IDistanceService distances, IRaceService races) : Controller
    {
        public async Task<IActionResult> Create(int raceId)
        {
            var race = await races.GetAsync(raceId);
            if (race == null)
                return NotFound();

            SetRaceInfo(race);
            return View(new Distance { RaceId = raceId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,LengthKm,ParticipantLimit,Fee,RouteJson,RaceId")] Distance distance)
        {
            var race = await races.GetAsync(distance.RaceId);
            if (race == null)
                return NotFound();

            if (!ModelState.IsValid)
            {
                SetRaceInfo(race);
                return View(distance);
            }

            await distances.CreateAsync(distance);
            return RedirectToAction("Race", "Admin", new { id = distance.RaceId });
        }

        public async Task<IActionResult> Edit(int id)
        {
            var distance = await distances.GetWithRaceAsync(id);
            if (distance == null)
                return NotFound();

            SetRaceInfo(distance.Race!);
            return View(distance);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,LengthKm,ParticipantLimit,Fee,RouteJson,RaceId")] Distance distance)
        {
            if (id != distance.Id)
                return NotFound();

            var limitError = await distances.ValidateLimitAsync(distance);
            if (limitError != null)
                ModelState.AddModelError(nameof(Distance.ParticipantLimit), limitError);

            if (!ModelState.IsValid)
            {
                var race = await races.GetAsync(distance.RaceId);
                if (race == null)
                    return NotFound();

                SetRaceInfo(race);
                return View(distance);
            }

            await distances.UpdateAsync(distance);
            return RedirectToAction("Race", "Admin", new { id = distance.RaceId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var distance = await distances.GetWithRaceAsync(id);
            if (distance == null)
                return NotFound();

            if (!await distances.DeleteAsync(distance))
                TempData["Error"] = $"Nie można usunąć dystansu „{distance.Name}”, są na niego zapisy.";

            return RedirectToAction("Race", "Admin", new { id = distance.RaceId });
        }

        private void SetRaceInfo(Race race)
        {
            ViewBag.RaceName = race.Name;
            ViewBag.Place = race.District != null ? $"{race.District}, {race.City}" : race.City;
        }
    }
}
