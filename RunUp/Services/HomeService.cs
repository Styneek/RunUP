using Microsoft.EntityFrameworkCore;
using RunUp.Data;
using RunUp.ViewModels;

namespace RunUp.Services
{
    public class HomeService(ApplicationDbContext context, IRaceService races) : IHomeService
    {
        public async Task<HomeViewModel> GetHomeAsync()
        {
            var now = DateTime.Now;
            var upcoming = (await races.GetRacesAsync(null, null, null))
                .Where(c => c.Race.StartDate > now)
                .ToList();

            var routes = await context.Distances
                .Where(d => d.RouteJson != null && d.Race!.StartDate > now)
                .OrderBy(d => d.Race!.StartDate)
                .ThenBy(d => d.LengthKm)
                .Select(d => new RouteItem
                {
                    DistanceId = d.Id,
                    RaceId = d.RaceId,
                    RaceName = d.Race!.Name,
                    DistanceName = d.Name,
                    LengthKm = d.LengthKm,
                    Place = d.Race.District != null ? d.Race.City + ", " + d.Race.District : d.Race.City,
                    StartDate = d.Race.StartDate,
                    Registered = d.Registrations.Count(),
                    Limit = d.ParticipantLimit,
                    Points = d.RouteJson!
                })
                .Take(8)
                .ToListAsync();

            return new HomeViewModel
            {
                NextRace = upcoming.FirstOrDefault(),
                Upcoming = upcoming.Take(4).ToList(),
                Routes = routes,
                RaceCount = upcoming.Count,
                CityCount = upcoming.Select(c => c.Race.City).Distinct().Count(),
                RunnerCount = await context.Registrations.CountAsync()
            };
        }
    }
}
