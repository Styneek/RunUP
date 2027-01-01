using System.ComponentModel.DataAnnotations;

namespace RunUp.Models
{
    public enum RegistrationStatus
    {
        [Display(Name = "Zapisy otwarte")]
        Open,

        [Display(Name = "Ostatnie miejsca")]
        LastSpots,

        [Display(Name = "Brak miejsc")]
        Full,

        [Display(Name = "Zakończony")]
        Finished
    }
}
