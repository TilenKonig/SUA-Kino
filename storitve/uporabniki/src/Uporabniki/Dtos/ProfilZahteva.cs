using System.ComponentModel.DataAnnotations;
using Uporabniki.Models;

namespace Uporabniki.Dtos;

public record ProfilZahteva
{
    // Postgres ne sprejme vseh kontrolnih znakov
    private const string VzorecImena = @"^\P{Cc}*$";

    [Required(ErrorMessage = "Vnesite ime.")]
    [StringLength(Uporabnik.NajvecjaDolzinaImena, ErrorMessage = "Ime ima lahko največ {1} znakov.")]
    [RegularExpression(VzorecImena, ErrorMessage = "Ime vsebuje nedovoljene znake.")]
    public string Ime { get; init; } = string.Empty;

    [Required(ErrorMessage = "Vnesite email.")]
    [StringLength(Uporabnik.NajvecjaDolzinaEmaila, ErrorMessage = "Email ima lahko največ {1} znakov.")]
    [RegularExpression(PravilaPolj.VzorecEmaila, ErrorMessage = "Email ni veljaven.")]
    public string Email { get; init; } = string.Empty;
}
