using Microsoft.EntityFrameworkCore;
using RunUp.Data;
using RunUp.Models;
using RunUp.ViewModels;

namespace RunUp.Services
{
    public class ResultsService(ApplicationDbContext context, IAgeCategoryService ageCategories) : IResultsService
    {
        public Task<List<ResultsIndexItem>> GetFinishedDistancesAsync() =>
            context.Distances
                .Include(d => d.Race)
                .Where(d => d.Registrations.Any(r => r.FinishTime != null))
                .OrderByDescending(d => d.Race!.StartDate)
                .Select(d => new ResultsIndexItem
                {
                    Distance = d,
                    Finishers = d.Registrations.Count(r => r.FinishTime != null)
                })
                .ToListAsync();

        public async Task<ResultsViewModel?> GetResultsAsync(int distanceId, Sex? sex, string? category, string? search, string? userId)
        {
            var distance = await context.Distances.Include(d => d.Race).FirstOrDefaultAsync(d => d.Id == distanceId);
            if (distance == null)
                return null;

            var finishers = await context.Registrations
                .Where(r => r.DistanceId == distanceId && r.FinishTime != null)
                .ToListAsync();

            var all = BuildRanking(finishers, distance, userId);

            var rows = all.AsEnumerable();
            if (sex != null)
                rows = rows.Where(r => r.Sex == sex);
            if (!string.IsNullOrEmpty(category))
                rows = rows.Where(r => r.Category == category);
            if (!string.IsNullOrEmpty(search))
                rows = rows.Where(r => r.Name.Contains(search, StringComparison.OrdinalIgnoreCase));

            return new ResultsViewModel
            {
                Distance = distance,
                Rows = rows.ToList(),
                Categories = SummarizeCategories(all),
                Sex = sex,
                Category = category,
                Search = search,
                TotalFinishers = all.Count
            };
        }

        private List<ResultRow> BuildRanking(List<Registration> finishers, Distance distance, string? userId)
        {
            var raceDate = distance.Race!.StartDate;

            var all = finishers
                .OrderBy(r => r.FinishTime)
                .Select((r, index) => new ResultRow
                {
                    Place = index + 1,
                    BibNumber = r.BibNumber,
                    Name = $"{r.LastName} {r.FirstName}",
                    Club = r.Club,
                    Sex = r.Sex,
                    Category = ageCategories.GetCategory(r.Sex, r.BirthDate, raceDate),
                    Time = r.FinishTime!.Value,
                    Pace = TimeSpan.FromSeconds(Math.Round(r.FinishTime!.Value.TotalSeconds / distance.LengthKm)),
                    IsMine = r.UserId == userId
                })
                .ToList();

            foreach (var group in all.GroupBy(r => r.Sex))
            {
                var place = 1;
                foreach (var row in group)
                    row.SexPlace = place++;
            }

            return all;
        }

        private static List<CategorySummary> SummarizeCategories(List<ResultRow> rows) =>
            rows
                .GroupBy(r => r.Category)
                .Select(g => new CategorySummary
                {
                    Category = g.Key,
                    Count = g.Count(),
                    Best = g.Min(r => r.Time),
                    Average = TimeSpan.FromSeconds(Math.Round(g.Average(r => r.Time.TotalSeconds)))
                })
                .OrderBy(c => c.Category)
                .ToList();
    }
}
