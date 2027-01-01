using Microsoft.EntityFrameworkCore;
using RunUp.Data;
using RunUp.Models;
using RunUp.ViewModels;

namespace RunUp.Services
{
    public class StatsService(ApplicationDbContext context) : IStatsService
    {
        public async Task<DashboardViewModel> GetDashboardAsync()
        {
            var now = DateTime.Now;

            var distances = await context.Distances
                .OrderBy(d => d.Race!.StartDate < now)
                .ThenBy(d => d.Race!.StartDate)
                .ThenBy(d => d.LengthKm)
                .Select(d => new DistanceFill
                {
                    DistanceId = d.Id,
                    RaceId = d.RaceId,
                    RaceName = d.Race!.Name,
                    DistanceName = d.Name,
                    StartDate = d.Race.StartDate,
                    Registered = d.Registrations.Count(),
                    Limit = d.ParticipantLimit,
                    Revenue = d.Registrations.Count() * d.Fee
                })
                .ToListAsync();

            var bySex = await context.Registrations
                .GroupBy(r => r.Sex)
                .Select(g => new { Sex = g.Key, Count = g.Count() })
                .ToListAsync();

            var topClubs = await context.Registrations
                .Where(r => r.Club != null && r.Club != "")
                .GroupBy(r => r.Club!)
                .Select(g => new ClubCount { Club = g.Key, Count = g.Count() })
                .OrderByDescending(c => c.Count)
                .Take(5)
                .ToListAsync();

            var recent = await context.Registrations
                .Include(r => r.Distance).ThenInclude(d => d!.Race)
                .OrderByDescending(r => r.RegisteredAt)
                .Take(6)
                .ToListAsync();

            return new DashboardViewModel
            {
                Registrations = distances.Sum(d => d.Registered),
                Revenue = distances.Sum(d => d.Revenue),
                UpcomingRaces = await context.Races.CountAsync(r => r.StartDate > now),
                Users = await context.Users.CountAsync(),
                Finishers = await context.Registrations.CountAsync(r => r.FinishTime != null),
                Women = bySex.FirstOrDefault(s => s.Sex == Sex.Female)?.Count ?? 0,
                Men = bySex.FirstOrDefault(s => s.Sex == Sex.Male)?.Count ?? 0,
                Distances = distances,
                Months = await GetMonthsAsync(),
                TopClubs = topClubs,
                Recent = recent
            };
        }

        private async Task<List<MonthCount>> GetMonthsAsync()
        {
            var counts = await context.Registrations
                .GroupBy(r => new { r.RegisteredAt.Year, r.RegisteredAt.Month })
                .Select(g => new MonthCount { Year = g.Key.Year, Month = g.Key.Month, Count = g.Count() })
                .ToListAsync();

            if (counts.Count == 0)
                return counts;

            var first = counts.Min(c => new DateTime(c.Year, c.Month, 1));
            var last = counts.Max(c => new DateTime(c.Year, c.Month, 1));
            var months = new List<MonthCount>();

            for (var m = first; m <= last; m = m.AddMonths(1))
            {
                months.Add(counts.FirstOrDefault(c => c.Year == m.Year && c.Month == m.Month)
                           ?? new MonthCount { Year = m.Year, Month = m.Month });
            }

            return months;
        }
    }
}
