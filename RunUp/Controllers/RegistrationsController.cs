using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RunUp.Models;
using RunUp.Services;

namespace RunUp.Controllers
{
    [Authorize]
    public class RegistrationsController(
        IRegistrationService registrations,
        IDistanceService distances,
        UserManager<IdentityUser> userManager) : Controller
    {
        public async Task<IActionResult> Create(int distanceId)
        {
            var distance = await distances.GetWithRaceAsync(distanceId);
            if (distance == null)
                return NotFound();

            ViewBag.Distance = distance;
            return View(new Registration { DistanceId = distanceId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("FirstName,LastName,Sex,BirthDate,Club,EmergencyPhone,DistanceId")] Registration registration)
        {
            var distance = await distances.GetWithRaceAsync(registration.DistanceId);
            if (distance == null)
                return NotFound();

            var error = await registrations.ValidateNewAsync(distance);
            if (error != null)
                ModelState.AddModelError("", error);

            ModelState.Remove(nameof(Registration.UserId));

            if (!ModelState.IsValid)
            {
                ViewBag.Distance = distance;
                return View(registration);
            }

            await registrations.CreateAsync(registration, userManager.GetUserId(User)!);
            return RedirectToAction("Details", "Races", new { id = distance.RaceId });
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> List(int distanceId, string? search)
        {
            var distance = await distances.GetWithRaceAsync(distanceId);
            if (distance == null)
                return NotFound();

            ViewBag.Distance = distance;
            ViewBag.Search = search;
            return View(await registrations.GetForDistanceAsync(distanceId, search));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> EditResult(int id)
        {
            var registration = await registrations.GetWithRaceAsync(id);
            if (registration == null)
                return NotFound();

            return View(registration);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> EditResult(int id, int? bibNumber, TimeSpan? finishTime)
        {
            var registration = await registrations.GetWithRaceAsync(id);
            if (registration == null)
                return NotFound();

            foreach (var (field, message) in await registrations.ValidateResultAsync(registration, bibNumber, finishTime))
                ModelState.AddModelError(field, message);

            if (!ModelState.IsValid)
                return View(registration);

            await registrations.UpdateResultAsync(registration, bibNumber, finishTime);
            return RedirectToAction(nameof(List), new { distanceId = registration.DistanceId });
        }
    }
}
