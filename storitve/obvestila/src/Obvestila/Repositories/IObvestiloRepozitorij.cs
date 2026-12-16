using Obvestila.Models;

namespace Obvestila.Repositories;

public interface IObvestiloRepozitorij
{
    Task DodajAsync(IReadOnlyCollection<Obvestilo> obvestila, CancellationToken prekinitev);

    /// <summary>Obvestila uporabnika, najnovejša prva.</summary>
    Task<List<Obvestilo>> NajdiPoUporabnikuAsync(
        int uporabnikId,
        int preskoci,
        int stevilo,
        CancellationToken prekinitev);

    Task<Obvestilo?> NajdiPoIdAsync(int id, CancellationToken prekinitev);

    /// <returns><c>false</c>, če obvestilo ne obstaja.</returns>
    Task<bool> PosodobiSporociloAsync(int id, string sporocilo, CancellationToken prekinitev);

    /// <returns><c>false</c>, če obvestilo ne obstaja.</returns>
    Task<bool> OznaciPrebranoAsync(int id, bool prebrano, CancellationToken prekinitev);

    /// <returns><c>false</c>, če obvestilo ne obstaja.</returns>
    Task<bool> IzbrisiAsync(int id, CancellationToken prekinitev);

    Task<int> IzbrisiPoUporabnikihAsync(int[] uporabnikIdji, CancellationToken prekinitev);
}
