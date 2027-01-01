using RunUp.Models;
using RunUp.ViewModels;

namespace RunUp.Services
{
    public interface IResultsService
    {
        Task<List<ResultsIndexItem>> GetFinishedDistancesAsync();
        Task<ResultsViewModel?> GetResultsAsync(int distanceId, Sex? sex, string? category, string? search, string? userId);
    }
}
