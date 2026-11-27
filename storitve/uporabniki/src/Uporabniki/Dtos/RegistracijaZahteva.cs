using System.ComponentModel.DataAnnotations;
using Uporabniki.Models;

namespace Uporabniki.Dtos;

public sealed record RegistracijaZahteva
{
    // Kontrolnih znakov Postgres in email ne dovolita
    private const string VzorecImena = @"^\P{Cc}*$";

    // Presledki ob robovih so dovoljeni, ker jih servis obreže
    private const string VzorecEmaila = @"^\s*[^@\s\p{Cc}]+@[^@\s\p{Cc}]+\s*$";

    [Required(ErrorMessage = "Vnesite ime.")]
    [StringLength(Uporabnik.NajvecjaDolzinaImena, ErrorMessage = "Ime ima lahko največ {1} znakov.")]
    [RegularExpression(VzorecImena, ErrorMessage = "Ime vsebuje nedovoljene znake.")]
    public string Ime { get; init; } = string.Empty;

    [Required(ErrorMessage = "Vnesite email.")]
    [StringLength(Uporabnik.NajvecjaDolzinaEmaila, ErrorMessage = "Email ima lahko največ {1} znakov.")]
    [RegularExpression(VzorecEmaila, ErrorMessage = "Email ni veljaven.")]
    public string Email { get; init; } = string.Empty;

    [Required(ErrorMessage = "Vnesite geslo.")]
    [StringLength(128, MinimumLength = 8, ErrorMessage = "Geslo mora imeti od {2} do {1} znakov.")]
    public string Geslo { get; init; } = string.Empty;
}
