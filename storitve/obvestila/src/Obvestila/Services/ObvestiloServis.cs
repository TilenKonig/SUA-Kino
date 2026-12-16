using Obvestila.Dtos;
using Obvestila.Models;
using Obvestila.Repositories;

namespace Obvestila.Services;

public class ObvestiloServis(
    IObvestiloRepozitorij repozitorij,
    ILogger<ObvestiloServis> dnevnik) : IObvestiloServis
{
    public async Task<ObvestiloOdgovor> UstvariAsync(int uporabnikId, string sporocilo, CancellationToken prekinitev)
    {
        var ustvarjena = await UstvariSkupinskoAsync([uporabnikId], sporocilo, prekinitev);

        return ustvarjena[0];
    }

    public async Task<IReadOnlyList<ObvestiloOdgovor>> UstvariSkupinskoAsync(
        int[] prejemniki,
        string sporocilo,
        CancellationToken prekinitev)
    {
        var ustvarjeno = ZdajVMikrosekundah();
        var obvestila = prejemniki
            .Distinct()
            .Select(prejemnik => new Obvestilo
            {
                UporabnikId = prejemnik,
                Sporocilo = sporocilo.Trim(),
                Ustvarjeno = ustvarjeno
            })
            .ToList();

        await repozitorij.DodajAsync(obvestila, prekinitev);
        dnevnik.LogInformation(
            "Ustvarjena obvestila za uporabnike {Idji}.",
            obvestila.Select(obvestilo => obvestilo.UporabnikId));

        return obvestila.Select(VOdgovor).ToList();
    }

    public async Task<IReadOnlyList<ObvestiloOdgovor>> NajdiPoUporabnikuAsync(
        int uporabnikId,
        int stran,
        int velikost,
        CancellationToken prekinitev)
    {
        var preskoci = (stran - 1) * velikost;
        var obvestila = await repozitorij.NajdiPoUporabnikuAsync(uporabnikId, preskoci, velikost, prekinitev);

        return obvestila.Select(VOdgovor).ToList();
    }

    public async Task<ObvestiloOdgovor?> NajdiAsync(int id, CancellationToken prekinitev)
    {
        var obvestilo = await repozitorij.NajdiPoIdAsync(id, prekinitev);

        if (obvestilo is null)
            return null;

        return VOdgovor(obvestilo);
    }

    public async Task<ObvestiloOdgovor?> PosodobiSporociloAsync(
        int id,
        string sporocilo,
        CancellationToken prekinitev)
    {
        if (!await repozitorij.PosodobiSporociloAsync(id, sporocilo.Trim(), prekinitev))
            return null;

        dnevnik.LogInformation("Posodobljeno sporočilo obvestila {Id}.", id);

        return await NajdiAsync(id, prekinitev);
    }

    public async Task<ObvestiloOdgovor?> OznaciPrebranoAsync(int id, bool prebrano, CancellationToken prekinitev)
    {
        if (!await repozitorij.OznaciPrebranoAsync(id, prebrano, prekinitev))
            return null;

        dnevnik.LogInformation("Obvestilu {Id} nastavljeno prebrano na {Prebrano}.", id, prebrano);

        return await NajdiAsync(id, prekinitev);
    }

    public async Task<bool> IzbrisiAsync(int id, CancellationToken prekinitev)
    {
        if (!await repozitorij.IzbrisiAsync(id, prekinitev))
            return false;

        dnevnik.LogInformation("Izbrisano obvestilo {Id}.", id);

        return true;
    }

    public async Task IzbrisiPoUporabnikihAsync(int[] uporabnikIdji, CancellationToken prekinitev)
    {
        var stevilo = await repozitorij.IzbrisiPoUporabnikihAsync(uporabnikIdji, prekinitev);
        dnevnik.LogInformation("Izbrisana obvestila: {Stevilo} (uporabniki {Idji}).", stevilo, uporabnikIdji);
    }

    // Postgres hrani mikrosekunde, odgovor ob ustvarjanju mora biti enak kasnejšemu branju
    private static DateTime ZdajVMikrosekundah()
    {
        var zdaj = DateTime.UtcNow;

        return zdaj.AddTicks(-(zdaj.Ticks % TimeSpan.TicksPerMicrosecond));
    }

    private static ObvestiloOdgovor VOdgovor(Obvestilo obvestilo)
    {
        return new ObvestiloOdgovor(
            obvestilo.Id,
            obvestilo.UporabnikId,
            obvestilo.Sporocilo,
            obvestilo.Ustvarjeno,
            obvestilo.Prebrano);
    }
}
