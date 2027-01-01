namespace RunUp.ViewModels
{
    public class HomeViewModel
    {
        public RaceCard? NextRace { get; set; }
        public List<RaceCard> Upcoming { get; set; } = new();
        public List<RouteItem> Routes { get; set; } = new();
        public int RaceCount { get; set; }
        public int CityCount { get; set; }
        public int RunnerCount { get; set; }
    }

    public class RouteItem
    {
        public int DistanceId { get; set; }
        public int RaceId { get; set; }
        public string RaceName { get; set; } = string.Empty;
        public string DistanceName { get; set; } = string.Empty;
        public double LengthKm { get; set; }
        public string Place { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public int Registered { get; set; }
        public int Limit { get; set; }
        public string Points { get; set; } = "[]";
    }
}
