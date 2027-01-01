using RunUp.ViewModels;

namespace RunUp.Services
{
    public interface IHomeService
    {
        Task<HomeViewModel> GetHomeAsync();
    }
}
