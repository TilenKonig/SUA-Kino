using System.ComponentModel.DataAnnotations;

namespace Obvestila.Dtos;

public sealed record SkupinskoObvestiloZahteva : SporociloZahteva
{
    [Required(ErrorMessage = "Navedite prejemnike.")]
    [SeznamId]
    public int[]? Prejemniki { get; init; }
}
