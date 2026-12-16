using Microsoft.AspNetCore.Identity;
using Uporabniki.Auth;
using Uporabniki.Clients;
using Uporabniki.Dtos;
using Uporabniki.Models;
using Uporabniki.Repositories;

namespace Uporabniki.Services;

public class UporabnikServis(
    IUporabnikRepozitorij repozitorij,
    IPasswordHasher<Uporabnik> zgoscevalnikGesel,
    IIzdajateljZetonov izdajateljZetonov,
    IObvestilaOdjemalec obvestila,
    ILogger<UporabnikServis> dnevnik) : IUporabnikServis
{
    public async Task<UporabnikOdgovor?> RegistrirajAsync(RegistracijaZahteva zahteva, CancellationToken prekinitev)
    {
        var uporabnik = NovUporabnik(zahteva, Vloge.Uporabnik);

        if (!await repozitorij.PoskusiDodatiAsync(uporabnik, prekinitev))
            return null;

        dnevnik.LogInformation("Registriran uporabnik {Id}.", uporabnik.Id);

        return VOdgovor(uporabnik);
    }

    public async Task<PrijavaOdgovor?> PrijaviAsync(PrijavaZahteva zahteva, CancellationToken prekinitev)
    {
        var uporabnik = await repozitorij.NajdiPoEmailuAsync(NormalizirajEmail(zahteva.Email), prekinitev);

        if (uporabnik is null)
        {
            // Enako zahtevno delo, da čas odgovora ne razkrije, ali email obstaja
            zgoscevalnikGesel.HashPassword(null!, zahteva.Geslo);
            dnevnik.LogWarning("Neuspešna prijava: uporabnik z vpisanim emailom ne obstaja.");
            return null;
        }

        var preverjanje = zgoscevalnikGesel.VerifyHashedPassword(uporabnik, uporabnik.GesloHash, zahteva.Geslo);

        if (preverjanje == PasswordVerificationResult.Failed)
        {
            dnevnik.LogWarning("Neuspešna prijava uporabnika {Id}: napačno geslo.", uporabnik.Id);
            return null;
        }

        dnevnik.LogInformation("Prijava uporabnika {Id} je uspela.", uporabnik.Id);

        return izdajateljZetonov.Izdaj(uporabnik);
    }

    public async Task<UporabnikOdgovor?> NajdiAsync(int id, CancellationToken prekinitev)
    {
        var uporabnik = await repozitorij.NajdiPoIdAsync(id, prekinitev);

        if (uporabnik is null)
            return null;

        return VOdgovor(uporabnik);
    }

    public async Task<IReadOnlyList<UporabnikOdgovor>> NajdiStranAsync(
        int stran,
        int velikost,
        CancellationToken prekinitev)
    {
        var preskoci = (stran - 1) * velikost;
        var uporabniki = await repozitorij.NajdiStranAsync(preskoci, velikost, prekinitev);

        return uporabniki.Select(VOdgovor).ToList();
    }

    public async Task<(IzidSpremembe Izid, UporabnikOdgovor? Uporabnik)> PosodobiProfilAsync(
        int id,
        ProfilZahteva zahteva,
        CancellationToken prekinitev)
    {
        var ime = zahteva.Ime.Trim();
        var email = NormalizirajEmail(zahteva.Email);
        var izid = await repozitorij.PosodobiProfilAsync(id, ime, email, prekinitev);

        if (izid != IzidSpremembe.Uspeh)
            return (izid, null);

        var uporabnik = await NajdiAsync(id, prekinitev);

        if (uporabnik is null)
            return (IzidSpremembe.NeObstaja, null);

        dnevnik.LogInformation("Posodobljen profil uporabnika {Id}.", id);

        return (IzidSpremembe.Uspeh, uporabnik);
    }

    public async Task<IzidMenjaveGesla> SpremeniGesloAsync(
        int id,
        GesloZahteva zahteva,
        CancellationToken prekinitev)
    {
        var uporabnik = await repozitorij.NajdiPoIdAsync(id, prekinitev);

        if (uporabnik is null)
            return IzidMenjaveGesla.NeObstaja;

        var preverjanje = zgoscevalnikGesel.VerifyHashedPassword(uporabnik, uporabnik.GesloHash, zahteva.StaroGeslo);

        if (preverjanje == PasswordVerificationResult.Failed)
        {
            dnevnik.LogWarning("Menjava gesla uporabnika {Id} zavrnjena: napačno trenutno geslo.", id);
            return IzidMenjaveGesla.NapacnoGeslo;
        }

        var gesloHash = zgoscevalnikGesel.HashPassword(uporabnik, zahteva.NovoGeslo);

        if (!await repozitorij.PosodobiGesloAsync(id, gesloHash, prekinitev))
            return IzidMenjaveGesla.NeObstaja;

        dnevnik.LogInformation("Zamenjano geslo uporabnika {Id}.", id);

        return IzidMenjaveGesla.Uspeh;
    }

    public async Task<IzidIzbrisa> IzbrisiAsync(int id, string avtorizacija, CancellationToken prekinitev)
    {
        if (await repozitorij.NajdiPoIdAsync(id, prekinitev) is null)
            return IzidIzbrisa.NeObstaja;

        return await IzbrisiVecAsync([id], avtorizacija, prekinitev);
    }

    public async Task<IzidIzbrisa> IzbrisiVecAsync(int[] idji, string avtorizacija, CancellationToken prekinitev)
    {
        // Najprej obvestila: ob napaki uporabnik ostane in izbris se lahko ponovi
        if (!await obvestila.PoskusiIzbrisatiAsync(idji, avtorizacija, prekinitev))
            return IzidIzbrisa.ObvestilaNedosegljiva;

        // Obvestil ni več, zato izbris dokončamo tudi, če odjemalec medtem prekine zahtevo
        var stevilo = await repozitorij.IzbrisiAsync(idji, CancellationToken.None);
        dnevnik.LogInformation("Izbrisani uporabniki: {Stevilo} (zahtevani ID-ji {Idji}).", stevilo, idji);

        return IzidIzbrisa.Uspeh;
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
