using RunUp.Models;

namespace RunUp.Services
{
    public interface IRegistrationStatusService
    {
        RegistrationStatus GetStatus(int registered, int limit, DateTime startDate);
        string GetLabel(RegistrationStatus status);
    }
}
