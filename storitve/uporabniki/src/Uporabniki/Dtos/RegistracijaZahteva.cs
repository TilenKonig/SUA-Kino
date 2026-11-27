using System.ComponentModel.DataAnnotations;
using Uporabniki.Models;

namespace Uporabniki.Dtos;

public sealed record RegistracijaZahteva(
    [Required, StringLength(Uporabnik.NajvecjaDolzinaImena)] string Ime,
    [Required, EmailAddress, StringLength(Uporabnik.NajvecjaDolzinaEmaila)] string Email,
    [Required, StringLength(128, MinimumLength = 8)] string Geslo);
