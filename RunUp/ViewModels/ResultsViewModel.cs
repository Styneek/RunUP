using RunUp.Models;

namespace RunUp.ViewModels
{
    public class ResultsIndexItem
    {
        public Distance Distance { get; set; } = null!;
        public int Finishers { get; set; }
    }

    public class ResultsViewModel
    {
        public Distance Distance { get; set; } = null!;
        public List<ResultRow> Rows { get; set; } = new();
        public List<CategorySummary> Categories { get; set; } = new();
        public Sex? Sex { get; set; }
        public string? Category { get; set; }
        public string? Search { get; set; }
        public int TotalFinishers { get; set; }
    }

    public class ResultRow
    {
        public int Place { get; set; }
        public int SexPlace { get; set; }
        public int? BibNumber { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Club { get; set; }
        public Sex Sex { get; set; }
        public string Category { get; set; } = string.Empty;
        public TimeSpan Time { get; set; }
        public TimeSpan Pace { get; set; }
        public bool IsMine { get; set; }
    }

    public class CategorySummary
    {
        public string Category { get; set; } = string.Empty;
        public int Count { get; set; }
        public TimeSpan Best { get; set; }
        public TimeSpan Average { get; set; }
    }
}
