using System.ComponentModel.DataAnnotations;

namespace Obvestila.Dtos;

public sealed record ObvestiloZahteva : SporociloZahteva
{
    // Nullable, da manjkajoče polje ne postane 0
    [Required(ErrorMessage = "Vnesite ID uporabnika.")]
    [Range(1, int.MaxValue, ErrorMessage = "ID uporabnika mora biti pozitivno število.")]
    public int? UporabnikId { get; init; }
}
