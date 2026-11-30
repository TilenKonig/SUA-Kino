using System.ComponentModel.DataAnnotations;

namespace Uporabniki.Dtos;

public sealed record RegistracijaZahteva : ProfilZahteva
{
    [Required(ErrorMessage = "Vnesite geslo.")]
    [StringLength(
        PravilaPolj.NajvecjaDolzinaGesla,
        MinimumLength = PravilaPolj.NajmanjsaDolzinaGesla,
        ErrorMessage = PravilaPolj.NapakaDolzineGesla)]
    public string Geslo { get; init; } = string.Empty;
}
