using Uporabniki.Models;

namespace Uporabniki.Repositories;

public interface IUporabnikRepozitorij
{
    /// <returns><c>false</c>, če uporabnik s tem emailom že obstaja.</returns>
    Task<bool> PoskusiDodatiAsync(Uporabnik uporabnik, CancellationToken prekinitev);

    Task<Uporabnik?> NajdiPoEmailuAsync(string email, CancellationToken prekinitev);

    Task<Uporabnik?> NajdiPoIdAsync(int id, CancellationToken prekinitev);

    /// <summary>Uporabniki, urejeni po ID-ju.</summary>
    Task<List<Uporabnik>> NajdiStranAsync(int preskoci, int stevilo, CancellationToken prekinitev);

    Task<IzidSpremembe> PosodobiProfilAsync(int id, string ime, string email, CancellationToken prekinitev);

    /// <returns><c>false</c>, če uporabnik ne obstaja.</returns>
    Task<bool> PosodobiGesloAsync(int id, string gesloHash, CancellationToken prekinitev);

    Task<int> IzbrisiAsync(int[] idji, CancellationToken prekinitev);
}
