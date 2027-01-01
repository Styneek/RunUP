using Microsoft.EntityFrameworkCore;
using RunUp.Data;
using RunUp.Models;

namespace RunUp.Services
{
    public class DistanceService(ApplicationDbContext context) : IDistanceService
    {
        public Task<Distance?> GetWithRaceAsync(int id) =>
            context.Distances.Include(d => d.Race).FirstOrDefaultAsync(d => d.Id == id);

        public async Task<string?> ValidateLimitAsync(Distance distance)
        {
            var registered = await context.Registrations.CountAsync(r => r.DistanceId == distance.Id);
            return distance.ParticipantLimit < registered
                ? $"Zapisanych jest już {registered} osób, limit nie może być mniejszy."
                : null;
        }

        public async Task CreateAsync(Distance distance)
        {
            context.Distances.Add(distance);
            await context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Distance distance)
        {
            context.Distances.Update(distance);
            await context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(Distance distance)
        {
            try
            {
                context.Distances.Remove(distance);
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
