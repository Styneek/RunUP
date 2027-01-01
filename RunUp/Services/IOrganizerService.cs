using RunUp.ViewModels;

namespace RunUp.Services
{
    public interface IOrganizerService
    {
        Task<List<OrganizerRaceRow>> GetRacesAsync(string? search, string? status);
        Task<OrganizerRaceViewModel?> GetRaceAsync(int id);
        Task<List<OrganizerResultsRow>> GetResultsToFillAsync();
    }
}
