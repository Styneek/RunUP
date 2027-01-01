using Microsoft.EntityFrameworkCore;
using RunUp.Data;
using RunUp.ViewModels;

namespace RunUp.Services
{
    public class OrganizerService(ApplicationDbContext context) : IOrganizerService
    {
        public async Task<List<OrganizerRaceRow>> GetRacesAsync(string? search, string? status)
        {
            var now = DateTime.Now;
            var query = context.Races.AsQueryable();

            query = status switch
            {
                "upcoming" => query.Where(r => r.StartDate >= now),
                "finished" => query.Where(r => r.StartDate < now),
                _ => query
            };

            var rows = await query
                .OrderBy(r => r.StartDate < now)
                .ThenBy(r => r.StartDate < now ? DateTime.MaxValue : r.StartDate)
                .ThenByDescending(r => r.StartDate)
                .Select(r => new OrganizerRaceRow
                {
                    Race = r,
                    DistanceCount = r.Distances.Count,
                    Registered = r.Distances.SelectMany(d => d.Registrations).Count(),
                    Limit = r.Distances.Sum(d => d.ParticipantLimit),
                    Revenue = r.Distances.Sum(d => d.Registrations.Count() * d.Fee)
                })
                .ToListAsync();

            return rows.Where(r => r.Race.Name.ContainsText(search) || r.Race.City.ContainsText(search)).ToList();
        }

        public async Task<OrganizerRaceViewModel?> GetRaceAsync(int id)
        {
            var race = await context.Races.FirstOrDefaultAsync(r => r.Id == id);
            if (race == null)
                return null;

            var distances = await context.Distances
                .Where(d => d.RaceId == id)
                .OrderBy(d => d.LengthKm)
                .Select(d => new OrganizerDistanceRow
                {
                    Distance = d,
                    Registered = d.Registrations.Count(),
                    WithBib = d.Registrations.Count(r => r.BibNumber != null),
                    WithTime = d.Registrations.Count(r => r.FinishTime != null)
                })
                .ToListAsync();

            return new OrganizerRaceViewModel { Race = race, Distances = distances };
        }

        public Task<List<OrganizerResultsRow>> GetResultsToFillAsync()
        {
            var now = DateTime.Now;
            return context.Distances
                .Include(d => d.Race)
                .Where(d => d.Race!.StartDate < now)
                .OrderByDescending(d => d.Race!.StartDate)
                .ThenBy(d => d.LengthKm)
                .Select(d => new OrganizerResultsRow
                {
                    Distance = d,
                    Registered = d.Registrations.Count(),
                    WithTime = d.Registrations.Count(r => r.FinishTime != null)
                })
                .ToListAsync();
        }
    }
}
