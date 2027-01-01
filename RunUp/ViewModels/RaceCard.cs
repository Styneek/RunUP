using RunUp.Models;

namespace RunUp.ViewModels
{
    public class RaceCard
    {
        public Race Race { get; set; } = null!;
        public List<string> DistanceNames { get; set; } = new();
        public int Registered { get; set; }
        public int Limit { get; set; }
        public int? MinFee { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
    }
}
