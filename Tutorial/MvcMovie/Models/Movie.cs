using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MvcMovie.Models;

public class Movie
{
    public int Id { get; set; }

    [Display(Name = "Tytuł")]
    [Required(ErrorMessage = "Podaj tytuł.")]
    [StringLength(60, MinimumLength = 3, ErrorMessage = "Tytuł musi mieć od 3 do 60 znaków.")]
    public string? Title { get; set; }

    [Display(Name = "Data premiery")]
    [DataType(DataType.Date)]
    public DateTime ReleaseDate { get; set; }

    [Display(Name = "Gatunek")]
    [Required(ErrorMessage = "Podaj gatunek.")]
    [StringLength(30)]
    [RegularExpression(@"^[A-Z]+[a-zA-Z\s]*$", ErrorMessage = "Gatunek zaczyna się wielką literą i ma tylko litery, np. Action.")]
    public string? Genre { get; set; }

    [Display(Name = "Cena")]
    [Range(1, 100, ErrorMessage = "Cena musi być od 1 do 100.")]
    [DataType(DataType.Currency)]
    [Column(TypeName = "decimal(18, 2)")]
    public decimal Price { get; set; }

    [Display(Name = "Kategoria wiekowa")]
    [Required(ErrorMessage = "Podaj kategorię wiekową.")]
    [StringLength(5)]
    [RegularExpression(@"^[A-Z]+[a-zA-Z0-9""'\s-]*$", ErrorMessage = "Kategoria zaczyna się wielką literą, np. PG-13.")]
    public string? Rating { get; set; }
}
