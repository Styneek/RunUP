using RunUp.Models;

namespace RunUp.ViewModels
{
    public class RaceDetailsViewModel
    {
        public Race Race { get; set; } = null!;
        public List<DistanceStats> Distances { get; set; } = new();
    }

    public class DistanceStats
    {
        public Distance Distance { get; set; } = null!;
        public int Registered { get; set; }

        public int FreeSpots => Distance.ParticipantLimit - Registered;
        public int FillPercent => Registered * 100 / Distance.ParticipantLimit;
    }
}
