using RunUp.ViewModels;

namespace RunUp.Services
{
    public interface IProfileService
    {
        Task<ProfileViewModel> GetProfileAsync(string userId);
    }
}
