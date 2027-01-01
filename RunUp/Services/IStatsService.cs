using RunUp.ViewModels;

namespace RunUp.Services
{
    public interface IStatsService
    {
        Task<DashboardViewModel> GetDashboardAsync();
    }
}
