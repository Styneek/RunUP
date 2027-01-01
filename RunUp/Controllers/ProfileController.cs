using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RunUp.Services;

namespace RunUp.Controllers
{
    [Authorize]
    public class ProfileController(IProfileService profiles, UserManager<IdentityUser> userManager) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var model = await profiles.GetProfileAsync(userManager.GetUserId(User)!);
            return View(model);
        }
    }
}
