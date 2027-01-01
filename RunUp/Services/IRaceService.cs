using RunUp.Models;
using RunUp.ViewModels;

namespace RunUp.Services
{
    public interface IRaceService
    {
        Task<List<RaceCard>> GetRacesAsync(string? search, string? city, string? sort);
        Task<List<string>> GetCitiesAsync();
        Task<RaceDetailsViewModel?> GetDetailsAsync(int id);
        Task<Race?> GetAsync(int id);
        Task<Race?> GetWithDistancesAsync(int id);
        Task CreateAsync(Race race);
        Task UpdateAsync(Race race);
        Task<bool> DeleteAsync(int id);
    }
}
