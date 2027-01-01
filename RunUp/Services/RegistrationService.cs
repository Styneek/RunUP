using Microsoft.EntityFrameworkCore;
using RunUp.Data;
using RunUp.Models;

namespace RunUp.Services
{
    public class RegistrationService(ApplicationDbContext context) : IRegistrationService
    {
        public async Task<string?> ValidateNewAsync(Distance distance)
        {
            if (distance.Race!.StartDate < DateTime.Now)
                return "Zapisy na ten bieg są zamknięte.";

            var taken = await context.Registrations.CountAsync(r => r.DistanceId == distance.Id);
            return taken >= distance.ParticipantLimit ? "Brak wolnych miejsc na tym dystansie." : null;
        }

        public async Task CreateAsync(Registration registration, string userId)
        {
            registration.UserId = userId;
            registration.RegisteredAt = DateTime.Now;
            context.Registrations.Add(registration);
            await context.SaveChangesAsync();
        }

        public async Task<List<Registration>> GetForDistanceAsync(int distanceId, string? search)
        {
            var registrations = await context.Registrations
                .Where(r => r.DistanceId == distanceId)
                .OrderBy(r => r.BibNumber == null)
                .ThenBy(r => r.BibNumber)
                .ThenBy(r => r.LastName)
                .ToListAsync();

            return registrations.Where(r => r.LastName.ContainsText(search)).ToList();
        }

        public Task<Registration?> GetWithRaceAsync(int id) =>
            context.Registrations
                .Include(r => r.Distance).ThenInclude(d => d!.Race)
                .FirstOrDefaultAsync(r => r.Id == id);

        public async Task<Dictionary<string, string>> ValidateResultAsync(Registration registration, int? bibNumber, TimeSpan? finishTime)
        {
            var errors = new Dictionary<string, string>();

            if (bibNumber != null && await context.Registrations.AnyAsync(r =>
                    r.DistanceId == registration.DistanceId && r.BibNumber == bibNumber && r.Id != registration.Id))
                errors[nameof(Registration.BibNumber)] = $"Numer {bibNumber} jest już zajęty na tym dystansie.";

            if (finishTime != null && registration.Distance!.Race!.StartDate > DateTime.Now)
                errors[nameof(Registration.FinishTime)] = "Nie można wpisać czasu przed startem biegu.";

            return errors;
        }

        public async Task UpdateResultAsync(Registration registration, int? bibNumber, TimeSpan? finishTime)
        {
            registration.BibNumber = bibNumber;
            registration.FinishTime = finishTime;
            await context.SaveChangesAsync();
        }
    }
}
