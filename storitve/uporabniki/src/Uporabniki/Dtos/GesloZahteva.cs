using System.ComponentModel.DataAnnotations;

namespace Uporabniki.Dtos;

public sealed record GesloZahteva
{
    [Required(ErrorMessage = "Vnesite trenutno geslo.")]
    [StringLength(PravilaPolj.NajvecjaDolzinaGesla, ErrorMessage = "Geslo ima lahko največ {1} znakov.")]
    public string StaroGeslo { get; init; } = string.Empty;

    [Required(ErrorMessage = "Vnesite novo geslo.")]
    [StringLength(
        PravilaPolj.NajvecjaDolzinaGesla,
        MinimumLength = PravilaPolj.NajmanjsaDolzinaGesla,
        ErrorMessage = PravilaPolj.NapakaDolzineGesla)]
    public string NovoGeslo { get; init; } = string.Empty;
}
