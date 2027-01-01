using RunUp.Models;

namespace RunUp.Services
{
    public class AgeCategoryService : IAgeCategoryService
    {
        public string GetCategory(Sex sex, DateTime birthDate, DateTime raceDate)
        {
            var age = raceDate.Year - birthDate.Year;
            if (birthDate.Date > raceDate.AddYears(-age))
                age--;

            var from = age < 20 ? 16 : Math.Min(age / 10 * 10, 60);
            return (sex == Sex.Female ? "K" : "M") + from;
        }
    }
}
