using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RunUp.Validation;

namespace RunUp.Models
{
    public class Registration
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Podaj imię")]
        [StringLength(50, ErrorMessage = "Maksymalnie {1} znaków.")]
        [Display(Name = "Imię")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Podaj nazwisko")]
        [StringLength(60, ErrorMessage = "Maksymalnie {1} znaków.")]
        [Display(Name = "Nazwisko")]
        public string LastName { get; set; } = string.Empty;

        [Display(Name = "Płeć")]
        public Sex Sex { get; set; }

        [Required(ErrorMessage = "Podaj datę urodzenia.")]
        [MinimumAge(16)]
        [Display(Name = "Data urodzenia")]
        [DataType(DataType.Date)]
        public DateTime BirthDate { get; set; }

        [StringLength(80, ErrorMessage = "Maksymalnie {1} znaków.")]
        [Display(Name = "Klub (opcjonalnie)")]
        public string? Club { get; set; }

        [Required(ErrorMessage = "Podaj telefon alarmowy")]
        [RegularExpression(@"^\d{9}$", ErrorMessage = "Telefon to 9 cyfr")]
        [Display(Name = "Telefon alarmowy")]
        public string EmergencyPhone { get; set; } = string.Empty;

        [Display(Name = "Numer startowy")]
        public int? BibNumber { get; set; }

        [Display(Name = "Czas na mecie")]
        public TimeSpan? FinishTime { get; set; }

        [ScaffoldColumn(false)]
        public DateTime RegisteredAt { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "To pole jest wymagane.")]
        [Display(Name = "Dystans")]
        public int DistanceId { get; set; }
        public Distance? Distance { get; set; }

        [HiddenInput(DisplayValue = false)]
        public string UserId { get; set; } = string.Empty;
        public IdentityUser? User { get; set; }
    }
}
