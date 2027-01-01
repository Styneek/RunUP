using System.ComponentModel.DataAnnotations;
using RunUp.Validation;

namespace RunUp.Models
{
    public class Race
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "To pole jest wymagane.")]
        [StringLength(100, ErrorMessage = "Maksymalnie {1} znaków.")]
        [Display(Name = "Nazwa biegu")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "To pole jest wymagane.")]
        [StringLength(60, ErrorMessage = "Maksymalnie {1} znaków.")]
        [Display(Name = "Miasto")]
        public string City { get; set; } = string.Empty;

        [StringLength(60, ErrorMessage = "Maksymalnie {1} znaków.")]
        [Display(Name = "Dzielnica")]
        public string? District { get; set; }

        [Required(ErrorMessage = "Podaj datę i godzinę startu.")]
        [FutureDate]
        [Display(Name = "Data i godzina startu")]
        [DataType(DataType.DateTime)]
        public DateTime StartDate { get; set; }

        [Display(Name = "Opis")]
        [DataType(DataType.MultilineText)]
        public string? Description { get; set; }

        public ICollection<Distance> Distances { get; set; } = new List<Distance>();
    }
}
