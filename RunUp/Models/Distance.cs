using System.ComponentModel.DataAnnotations;

namespace RunUp.Models
{
    public class Distance
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "To pole jest wymagane.")]
        [StringLength(30, ErrorMessage = "Maksymalnie {1} znaków.")]
        [Display(Name = "Nazwa dystansu")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "To pole jest wymagane.")]
        [Range(1, 500, ErrorMessage = "Długość musi wynosić od {1} do {2} km.")]
        [Display(Name = "Długość")]
        [DisplayFormat(DataFormatString = "{0:0.#} km")]
        public double LengthKm { get; set; }

        [Required(ErrorMessage = "To pole jest wymagane.")]
        [Range(1, 10000, ErrorMessage = "Limit miejsc musi wynosić od {1} do {2}.")]
        [Display(Name = "Limit miejsc")]
        public int ParticipantLimit { get; set; }

        [Required(ErrorMessage = "To pole jest wymagane.")]
        [Range(0, 1000, ErrorMessage = "Opłata musi wynosić od {1} do {2} zł.")]
        [Display(Name = "Opłata")]
        [DisplayFormat(DataFormatString = "{0} zł")]
        public int Fee { get; set; }

        [Display(Name = "Trasa")]
        public string? RouteJson { get; set; }

        [Required(ErrorMessage = "To pole jest wymagane.")]
        [Display(Name = "Bieg")]
        public int RaceId { get; set; }

        public Race? Race { get; set; }

        public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
    }
}
