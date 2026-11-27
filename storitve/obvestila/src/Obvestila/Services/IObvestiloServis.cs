using Obvestila.Dtos;

namespace Obvestila.Services;

public interface IObvestiloServis
{
    Task<ObvestiloOdgovor> UstvariAsync(int uporabnikId, string sporocilo, CancellationToken prekinitev);

    /// <summary>Obvestila uporabnika, najnovejša prva.</summary>
    Task<IReadOnlyList<ObvestiloOdgovor>> NajdiPoUporabnikuAsync(int uporabnikId, CancellationToken prekinitev);
}
