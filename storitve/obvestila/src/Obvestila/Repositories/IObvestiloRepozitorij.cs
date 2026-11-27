using Obvestila.Models;

namespace Obvestila.Repositories;

public interface IObvestiloRepozitorij
{
    Task DodajAsync(Obvestilo obvestilo, CancellationToken prekinitev);

    /// <summary>Obvestila uporabnika, najnovejša prva.</summary>
    Task<List<Obvestilo>> NajdiPoUporabnikuAsync(int uporabnikId, CancellationToken prekinitev);
}
