using RunUp.Models;

namespace RunUp.ViewModels
{
    public class OrganizerRaceRow
    {
        public Race Race { get; set; } = null!;
        public int DistanceCount { get; set; }
        public int Registered { get; set; }
        public int Limit { get; set; }
        public int Revenue { get; set; }
    }

    public class OrganizerRaceViewModel
    {
        public Race Race { get; set; } = null!;
        public List<OrganizerDistanceRow> Distances { get; set; } = new();

        public bool IsFinished => Race.StartDate < DateTime.Now;
        public int Registered => Distances.Sum(d => d.Registered);
        public int Limit => Distances.Sum(d => d.Distance.ParticipantLimit);
        public int Revenue => Distances.Sum(d => d.Revenue);
    }

    public class OrganizerDistanceRow
    {
        public Distance Distance { get; set; } = null!;
        public int Registered { get; set; }
        public int WithBib { get; set; }
        public int WithTime { get; set; }
        public int Revenue => Registered * Distance.Fee;
    }

    public class OrganizerResultsRow
    {
        public Distance Distance { get; set; } = null!;
        public int Registered { get; set; }
        public int WithTime { get; set; }
        public int Missing => Registered - WithTime;
    }
}
