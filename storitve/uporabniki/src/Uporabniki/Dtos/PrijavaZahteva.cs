using System.ComponentModel.DataAnnotations;
using Uporabniki.Models;

namespace Uporabniki.Dtos;

public sealed record PrijavaZahteva
{
    [Required(ErrorMessage = "Vnesite email.")]
    [StringLength(Uporabnik.NajvecjaDolzinaEmaila, ErrorMessage = "Email ima lahko največ {1} znakov.")]
    [RegularExpression(PravilaPolj.VzorecEmaila, ErrorMessage = "Email ni veljaven.")]
    public string Email { get; init; } = string.Empty;

    [Required(ErrorMessage = "Vnesite geslo.")]
    [StringLength(PravilaPolj.NajvecjaDolzinaGesla, ErrorMessage = "Geslo ima lahko največ {1} znakov.")]
    public string Geslo { get; init; } = string.Empty;
}
