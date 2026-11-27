using Microsoft.AspNetCore.Identity;
using Uporabniki.Auth;
using Uporabniki.Dtos;
using Uporabniki.Models;
using Uporabniki.Repositories;

namespace Uporabniki.Services;

public class UporabnikServis(
    IUporabnikRepozitorij repozitorij,
    IPasswordHasher<Uporabnik> zgoscevalnikGesel,
    IIzdajateljZetonov izdajateljZetonov) : IUporabnikServis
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

    public async Task<PrijavaOdgovor?> PrijaviAsync(PrijavaZahteva zahteva, CancellationToken prekinitev)
    {
        var uporabnik = await repozitorij.NajdiPoEmailuAsync(NormalizirajEmail(zahteva.Email), prekinitev);

        if (uporabnik is null)
        {
            // Enako zahtevno delo, da čas odgovora ne razkrije, ali email obstaja
            zgoscevalnikGesel.HashPassword(null!, zahteva.Geslo);
            return null;
        }

        var preverjanje = zgoscevalnikGesel.VerifyHashedPassword(uporabnik, uporabnik.GesloHash, zahteva.Geslo);

        if (preverjanje == PasswordVerificationResult.Failed)
            return null;

        return izdajateljZetonov.Izdaj(uporabnik);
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
