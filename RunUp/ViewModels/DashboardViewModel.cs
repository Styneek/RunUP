using RunUp.Models;

namespace RunUp.ViewModels
{
    public class DashboardViewModel
    {
        public int Registrations { get; set; }
        public int Revenue { get; set; }
        public int UpcomingRaces { get; set; }
        public int Users { get; set; }
        public int Finishers { get; set; }
        public int Women { get; set; }
        public int Men { get; set; }
        public List<DistanceFill> Distances { get; set; } = new();
        public List<MonthCount> Months { get; set; } = new();
        public List<ClubCount> TopClubs { get; set; } = new();
        public List<Registration> Recent { get; set; } = new();
    }

    public class DistanceFill
    {
        public int DistanceId { get; set; }
        public int RaceId { get; set; }
        public string RaceName { get; set; } = string.Empty;
        public string DistanceName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public int Registered { get; set; }
        public int Limit { get; set; }
        public int Revenue { get; set; }
    }

    public class MonthCount
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public int Count { get; set; }
    }

    public class ClubCount
    {
        public string Club { get; set; } = string.Empty;
        public int Count { get; set; }
    }
}
