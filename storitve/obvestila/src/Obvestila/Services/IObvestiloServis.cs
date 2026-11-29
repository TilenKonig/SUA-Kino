using Obvestila.Dtos;

namespace Obvestila.Services;

public interface IObvestiloServis
{
    Task<ObvestiloOdgovor> UstvariAsync(int uporabnikId, string sporocilo, CancellationToken prekinitev);

    /// <summary>Vsakemu prejemniku ustvari eno obvestilo.</summary>
    Task<IReadOnlyList<ObvestiloOdgovor>> UstvariSkupinskoAsync(
        int[] prejemniki,
        string sporocilo,
        CancellationToken prekinitev);

    /// <summary>Stran obvestil uporabnika, najnovejša prva.</summary>
    Task<IReadOnlyList<ObvestiloOdgovor>> NajdiPoUporabnikuAsync(
        int uporabnikId,
        int stran,
        int velikost,
        CancellationToken prekinitev);

    /// <returns><c>null</c>, če obvestilo ne obstaja.</returns>
    Task<ObvestiloOdgovor?> NajdiAsync(int id, CancellationToken prekinitev);

    /// <returns><c>null</c>, če obvestilo ne obstaja.</returns>
    Task<ObvestiloOdgovor?> PosodobiSporociloAsync(int id, string sporocilo, CancellationToken prekinitev);

    /// <returns><c>null</c>, če obvestilo ne obstaja.</returns>
    Task<ObvestiloOdgovor?> OznaciPrebranoAsync(int id, bool prebrano, CancellationToken prekinitev);

    /// <returns><c>false</c>, če obvestilo ne obstaja.</returns>
    Task<bool> IzbrisiAsync(int id, CancellationToken prekinitev);

    Task IzbrisiPoUporabnikihAsync(int[] uporabnikIdji, CancellationToken prekinitev);
}
