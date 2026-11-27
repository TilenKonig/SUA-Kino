using Microsoft.EntityFrameworkCore;
using Obvestila.Data;
using Obvestila.Models;

namespace Obvestila.Repositories;

public class ObvestiloRepozitorij(ObvestilaDbContext baza) : IObvestiloRepozitorij
{
    public async Task DodajAsync(Obvestilo obvestilo, CancellationToken prekinitev)
    {
        baza.Obvestila.Add(obvestilo);
        await baza.SaveChangesAsync(prekinitev);
    }

    public Task<List<Obvestilo>> NajdiPoUporabnikuAsync(int uporabnikId, CancellationToken prekinitev)
    {
        // Id razreši vrstni red obvestil z enakim časom
        return baza.Obvestila
            .AsNoTracking()
            .Where(o => o.UporabnikId == uporabnikId)
            .OrderByDescending(o => o.Ustvarjeno)
            .ThenByDescending(o => o.Id)
            .ToListAsync(prekinitev);
    }
}
