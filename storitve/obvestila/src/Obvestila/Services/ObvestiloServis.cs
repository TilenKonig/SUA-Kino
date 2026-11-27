using Obvestila.Dtos;
using Obvestila.Models;
using Obvestila.Repositories;

namespace Obvestila.Services;

public class ObvestiloServis(IObvestiloRepozitorij repozitorij) : IObvestiloServis
{
    public async Task<ObvestiloOdgovor> UstvariAsync(int uporabnikId, string sporocilo, CancellationToken prekinitev)
    {
        var obvestilo = new Obvestilo
        {
            UporabnikId = uporabnikId,
            Sporocilo = sporocilo.Trim(),
            Ustvarjeno = ZdajVMikrosekundah()
        };

        await repozitorij.DodajAsync(obvestilo, prekinitev);

        return VOdgovor(obvestilo);
    }

    // shortcut: seznam ni omejen, ko bo obvestil veliko, dodaj ostranjevanje
    public async Task<IReadOnlyList<ObvestiloOdgovor>> NajdiPoUporabnikuAsync(
        int uporabnikId,
        CancellationToken prekinitev)
    {
        var obvestila = await repozitorij.NajdiPoUporabnikuAsync(uporabnikId, prekinitev);

        return obvestila.Select(VOdgovor).ToList();
    }

    // Postgres hrani mikrosekunde, odgovor ob ustvarjanju mora biti enak kasnejšemu branju
    private static DateTime ZdajVMikrosekundah()
    {
        var zdaj = DateTime.UtcNow;

        return zdaj.AddTicks(-(zdaj.Ticks % TimeSpan.TicksPerMicrosecond));
    }

    private static ObvestiloOdgovor VOdgovor(Obvestilo obvestilo)
    {
        return new ObvestiloOdgovor(obvestilo.Id, obvestilo.UporabnikId, obvestilo.Sporocilo, obvestilo.Ustvarjeno);
    }
}
