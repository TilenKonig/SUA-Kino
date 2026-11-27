using Microsoft.AspNetCore.Identity;
using Uporabniki.Dtos;
using Uporabniki.Models;
using Uporabniki.Repositories;

namespace Uporabniki.Services;

public class UporabnikServis(
    IUporabnikRepozitorij repozitorij,
    IPasswordHasher<Uporabnik> zgoscevalnikGesel) : IUporabnikServis
{
    public async Task<UporabnikOdgovor?> RegistrirajAsync(RegistracijaZahteva zahteva, CancellationToken prekinitev)
    {
        var uporabnik = new Uporabnik
        {
            Ime = zahteva.Ime.Trim(),
            Email = NormalizirajEmail(zahteva.Email),
            Vloga = Vloge.Uporabnik,
            Ustvarjen = DateTime.UtcNow
        };

        uporabnik.GesloHash = zgoscevalnikGesel.HashPassword(uporabnik, zahteva.Geslo);

        if (!await repozitorij.PoskusiDodatiAsync(uporabnik, prekinitev))
            return null;

        return VOdgovor(uporabnik);
    }

    private static string NormalizirajEmail(string email)
    {
        return email.Trim().ToLowerInvariant();
    }

    private static UporabnikOdgovor VOdgovor(Uporabnik uporabnik)
    {
        return new UporabnikOdgovor(uporabnik.Id, uporabnik.Ime, uporabnik.Email, uporabnik.Vloga);
    }
}
