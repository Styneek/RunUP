using System.ComponentModel.DataAnnotations;
using System.Reflection;
using RunUp.Models;

namespace RunUp.Services
{
    public class RegistrationStatusService : IRegistrationStatusService
    {
        private const double LastSpotsThreshold = 0.9;

        public RegistrationStatus GetStatus(int registered, int limit, DateTime startDate)
        {
            if (startDate < DateTime.Now)
                return RegistrationStatus.Finished;
            if (registered >= limit)
                return RegistrationStatus.Full;
            if (registered >= limit * LastSpotsThreshold)
                return RegistrationStatus.LastSpots;
            return RegistrationStatus.Open;
        }

        public string GetLabel(RegistrationStatus status) =>
            typeof(RegistrationStatus).GetMember(status.ToString())[0]
                .GetCustomAttribute<DisplayAttribute>()?.Name ?? status.ToString();
    }
}
