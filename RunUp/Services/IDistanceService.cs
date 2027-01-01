using RunUp.Models;

namespace RunUp.Services
{
    public interface IDistanceService
    {
        Task<Distance?> GetWithRaceAsync(int id);
        Task<string?> ValidateLimitAsync(Distance distance);
        Task CreateAsync(Distance distance);
        Task UpdateAsync(Distance distance);
        Task<bool> DeleteAsync(Distance distance);
    }
}
