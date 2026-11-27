using System.ComponentModel.DataAnnotations;
using Uporabniki.Models;

namespace Uporabniki.Dtos;

public sealed record RegistracijaZahteva
{
    // Kontrolnih znakov Postgres in email ne dovolita
    private const string VzorecImena = @"^\P{Cc}*$";

    // Presledki ob robovih so dovoljeni, ker jih servis obreže
    private const string VzorecEmaila = @"^\s*[^@\s\p{Cc}]+@[^@\s\p{Cc}]+\s*$";

    [Required]
    [StringLength(Uporabnik.NajvecjaDolzinaImena)]
    [RegularExpression(VzorecImena)]
    public string Ime { get; init; } = string.Empty;

    [Required]
    [StringLength(Uporabnik.NajvecjaDolzinaEmaila)]
    [RegularExpression(VzorecEmaila)]
    public string Email { get; init; } = string.Empty;

    [Required]
    [StringLength(128, MinimumLength = 8)]
    public string Geslo { get; init; } = string.Empty;
}
