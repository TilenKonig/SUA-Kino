using System.ComponentModel.DataAnnotations;
using Obvestila.Models;

namespace Obvestila.Dtos;

public record SporociloZahteva
{
    // Postgres ne sprejme ničelnega znaka
    private const string VzorecSporocila = @"^[^\x00]*$";

    [Required(ErrorMessage = "Vnesite sporočilo.")]
    [StringLength(Obvestilo.NajvecjaDolzinaSporocila, ErrorMessage = "Sporočilo ima lahko največ {1} znakov.")]
    [RegularExpression(VzorecSporocila, ErrorMessage = "Sporočilo vsebuje nedovoljene znake.")]
    public string Sporocilo { get; init; } = string.Empty;
}
