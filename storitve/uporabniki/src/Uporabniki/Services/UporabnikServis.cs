using Microsoft.AspNetCore.Identity;
using Uporabniki.Auth;
using Uporabniki.Dtos;
using Uporabniki.Models;
using Uporabniki.Repositories;

namespace Uporabniki.Services;

public class UporabnikServis(
    IUporabnikRepozitorij repozitorij,
    IPasswordHasher<Uporabnik> zgoscevalnikGesel,
    IIzdajateljZetonov izdajateljZetonov,
    ILogger<UporabnikServis> dnevnik) : IUporabnikServis
{
    public async Task<UporabnikOdgovor?> RegistrirajAsync(RegistracijaZahteva zahteva, CancellationToken prekinitev)
    {
        var uporabnik = NovUporabnik(zahteva, Vloge.Uporabnik);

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

    public async Task<UporabnikOdgovor?> NajdiAsync(int id, CancellationToken prekinitev)
    {
        var uporabnik = await repozitorij.NajdiPoIdAsync(id, prekinitev);

        if (uporabnik is null)
            return null;

        return VOdgovor(uporabnik);
    }

    public async Task ZagotoviAdminaAsync(RegistracijaZahteva zahteva, CancellationToken prekinitev)
    {
        var email = NormalizirajEmail(zahteva.Email);
        var obstojeci = await repozitorij.NajdiPoEmailuAsync(email, prekinitev);

        if (obstojeci is null)
        {
            await repozitorij.PoskusiDodatiAsync(NovUporabnik(zahteva, Vloge.Admin), prekinitev);
            return;
        }

        // Obstoječega računa ne povišamo, ker ga je lahko registriral kdorkoli
        if (obstojeci.Vloga != Vloge.Admin)
            dnevnik.LogWarning("Admin ni ustvarjen, ker ADMIN_EMAIL že uporablja navaden uporabnik {Id}.", obstojeci.Id);
    }

    private Uporabnik NovUporabnik(RegistracijaZahteva zahteva, string vloga)
    {
        var uporabnik = new Uporabnik
        {
            Ime = zahteva.Ime.Trim(),
            Email = NormalizirajEmail(zahteva.Email),
            Vloga = vloga,
            Ustvarjen = DateTime.UtcNow
        };

        uporabnik.GesloHash = zgoscevalnikGesel.HashPassword(uporabnik, zahteva.Geslo);

        return uporabnik;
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
