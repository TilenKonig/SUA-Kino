using System.ComponentModel.DataAnnotations;
using Obvestila.Models;

namespace Obvestila.Dtos;

public sealed record ObvestiloZahteva
{
    // Postgres ne sprejme ničelnega znaka
    private const string VzorecSporocila = @"^[^\x00]*$";

    // Nullable, da manjkajoče polje ne postane 0
    [Required(ErrorMessage = "Vnesite ID uporabnika.")]
    [Range(1, int.MaxValue, ErrorMessage = "ID uporabnika mora biti pozitivno število.")]
    public int? UporabnikId { get; init; }

    [Required(ErrorMessage = "Vnesite sporočilo.")]
    [StringLength(Obvestilo.NajvecjaDolzinaSporocila, ErrorMessage = "Sporočilo ima lahko največ {1} znakov.")]
    [RegularExpression(VzorecSporocila, ErrorMessage = "Sporočilo vsebuje nedovoljene znake.")]
    public string Sporocilo { get; init; } = string.Empty;
}
