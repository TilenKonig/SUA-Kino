using Uporabniki.Models;

namespace Uporabniki.Repositories;

public interface IUporabnikRepozitorij
{
    /// <returns><c>false</c>, če uporabnik s tem emailom že obstaja.</returns>
    Task<bool> PoskusiDodatiAsync(Uporabnik uporabnik, CancellationToken prekinitev);

    Task<Uporabnik?> NajdiPoEmailuAsync(string email, CancellationToken prekinitev);

    Task<Uporabnik?> NajdiPoIdAsync(int id, CancellationToken prekinitev);
}
