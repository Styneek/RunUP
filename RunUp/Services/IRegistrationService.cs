using RunUp.Models;

namespace RunUp.Services
{
    public interface IRegistrationService
    {
        Task<string?> ValidateNewAsync(Distance distance);
        Task CreateAsync(Registration registration, string userId);
        Task<List<Registration>> GetForDistanceAsync(int distanceId, string? search);
        Task<Registration?> GetWithRaceAsync(int id);
        Task<Dictionary<string, string>> ValidateResultAsync(Registration registration, int? bibNumber, TimeSpan? finishTime);
        Task UpdateResultAsync(Registration registration, int? bibNumber, TimeSpan? finishTime);
    }
}
