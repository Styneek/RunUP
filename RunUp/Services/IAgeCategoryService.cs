using RunUp.Models;

namespace RunUp.Services
{
    public interface IAgeCategoryService
    {
        string GetCategory(Sex sex, DateTime birthDate, DateTime raceDate);
    }
}
