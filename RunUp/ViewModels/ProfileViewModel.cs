using RunUp.Models;

namespace RunUp.ViewModels
{
    public class ProfileViewModel
    {
        public List<Registration> Upcoming { get; set; } = new();
        public List<Registration> Finished { get; set; } = new();
        public List<PersonalRecord> Records { get; set; } = new();
        public double TotalKm { get; set; }
    }

    public class PersonalRecord
    {
        public string DistanceName { get; set; } = string.Empty;
        public double LengthKm { get; set; }
        public TimeSpan Time { get; set; }
        public string RaceName { get; set; } = string.Empty;
    }
}
