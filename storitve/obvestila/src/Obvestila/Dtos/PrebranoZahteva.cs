using System.ComponentModel.DataAnnotations;

namespace Obvestila.Dtos;

public sealed record PrebranoZahteva
{
    // Nullable, da manjkajoče polje ne postane false
    [Required(ErrorMessage = "Navedite, ali je obvestilo prebrano.")]
    public bool? Prebrano { get; init; }
}
