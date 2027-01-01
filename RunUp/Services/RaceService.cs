using System.Globalization;
using Microsoft.EntityFrameworkCore;
using RunUp.Data;
using RunUp.Models;
using RunUp.ViewModels;

namespace RunUp.Services
{
    public class RaceService(ApplicationDbContext context) : IRaceService
    {
        private static readonly StringComparer PolishOrder = StringComparer.Create(CultureInfo.GetCultureInfo("pl-PL"), ignoreCase: true);

        private static readonly string[] Photos =
        {
            "photo-f193163414-960.jpg", "photo-f54095070-960.jpg", "photo-f193163404-960.jpg",
            "photo-f91833252-960.jpg", "photo-f193163410-960.jpg", "photo-f120910015-960.jpg"
        };

        public async Task<List<RaceCard>> GetRacesAsync(string? search, string? city, string? sort)
        {
            var now = DateTime.Now;
            var query = context.Races.AsQueryable();

            if (!string.IsNullOrEmpty(city))
                query = query.Where(r => r.City == city);

            query = sort switch
            {
                "date_desc" => query.OrderByDescending(r => r.StartDate),
                _ => query.OrderBy(r => r.StartDate < now)
                          .ThenBy(r => r.StartDate < now ? DateTime.MaxValue : r.StartDate)
                          .ThenByDescending(r => r.StartDate)
            };

            var cards = await query
                .Select(r => new RaceCard
                {
                    Race = r,
                    DistanceNames = r.Distances.OrderBy(d => d.LengthKm).Select(d => d.Name).ToList(),
                    Registered = r.Distances.SelectMany(d => d.Registrations).Count(),
                    Limit = r.Distances.Sum(d => d.ParticipantLimit),
                    MinFee = r.Distances.Min(d => (int?)d.Fee)
                })
                .ToListAsync();

            foreach (var card in cards)
                card.ImageUrl = "/img/" + Photos[card.Race.Id % Photos.Length];

            cards = cards
                .Where(c => c.Race.Name.ContainsText(search) || c.Race.City.ContainsText(search) || c.Race.District.ContainsText(search))
                .ToList();

            if (sort == "name")
                cards = cards.OrderBy(c => c.Race.Name, PolishOrder).ToList();

            return cards;
        }

        public async Task<List<string>> GetCitiesAsync()
        {
            var cities = await context.Races.Select(r => r.City).Distinct().ToListAsync();
            return cities.OrderBy(c => c, PolishOrder).ToList();
        }

        public async Task<RaceDetailsViewModel?> GetDetailsAsync(int id)
        {
            var race = await context.Races.FirstOrDefaultAsync(r => r.Id == id);
            if (race == null)
                return null;

            var distances = await context.Distances
                .Where(d => d.RaceId == id)
                .Select(d => new DistanceStats
                {
                    Distance = d,
                    Registered = d.Registrations.Count()
                })
                .ToListAsync();

            return new RaceDetailsViewModel { Race = race, Distances = distances };
        }

        public async Task<Race?> GetAsync(int id) => await context.Races.FindAsync(id);

        public Task<Race?> GetWithDistancesAsync(int id) =>
            context.Races.Include(r => r.Distances).FirstOrDefaultAsync(r => r.Id == id);

        public async Task CreateAsync(Race race)
        {
            context.Races.Add(race);
            await context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Race race)
        {
            context.Races.Update(race);
            await context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var race = await context.Races.FindAsync(id);
            if (race == null)
                return true;

            try
            {
                context.Races.Remove(race);
                await context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException)
            {
                context.ChangeTracker.Clear();
                return false;
            }
        }
    }
}
