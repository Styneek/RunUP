using Microsoft.EntityFrameworkCore;
using RunUp.Data;
using RunUp.ViewModels;

namespace RunUp.Services
{
    public class ProfileService(ApplicationDbContext context) : IProfileService
    {
        public async Task<ProfileViewModel> GetProfileAsync(string userId)
        {
            var registrations = await context.Registrations
                .Where(r => r.UserId == userId)
                .Include(r => r.Distance)
                .ThenInclude(d => d!.Race)
                .ToListAsync();

            var finished = registrations
                .Where(r => r.FinishTime != null)
                .OrderByDescending(r => r.Distance!.Race!.StartDate)
                .ToList();

            var records = finished
                .GroupBy(r => r.Distance!.LengthKm)
                .Select(g => g.OrderBy(r => r.FinishTime).First())
                .Select(r => new PersonalRecord
                {
                    DistanceName = r.Distance!.Name,
                    LengthKm = r.Distance.LengthKm,
                    Time = r.FinishTime!.Value,
                    RaceName = r.Distance.Race!.Name
                })
                .OrderBy(p => p.LengthKm)
                .ToList();

            return new ProfileViewModel
            {
                Upcoming = registrations
                    .Where(r => r.Distance!.Race!.StartDate > DateTime.Now)
                    .OrderBy(r => r.Distance!.Race!.StartDate)
                    .ToList(),
                Finished = finished,
                Records = records,
                TotalKm = finished.Sum(r => r.Distance!.LengthKm)
            };
        }
    }
}
