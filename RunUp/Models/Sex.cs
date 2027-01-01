using System.ComponentModel.DataAnnotations;

namespace RunUp.Models
{
    public enum Sex
    {
        [Display(Name = "Kobieta")]
        Female,

        [Display(Name = "Mężczyzna")]
        Male
    }
}
