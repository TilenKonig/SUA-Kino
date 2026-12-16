using Microsoft.EntityFrameworkCore;
using Obvestila.Data;
using Obvestila.Models;

namespace Obvestila.Repositories;

public class ObvestiloRepozitorij(ObvestilaDbContext baza) : IObvestiloRepozitorij
{
    public async Task DodajAsync(IReadOnlyCollection<Obvestilo> obvestila, CancellationToken prekinitev)
    {
        baza.Obvestila.AddRange(obvestila);
        await baza.SaveChangesAsync(prekinitev);
    }

    public Task<List<Obvestilo>> NajdiPoUporabnikuAsync(
        int uporabnikId,
        int preskoci,
        int stevilo,
        CancellationToken prekinitev)
    {
        // Id razreši vrstni red obvestil z enakim časom
        return baza.Obvestila
            .AsNoTracking()
            .Where(o => o.UporabnikId == uporabnikId)
            .OrderByDescending(o => o.Ustvarjeno)
            .ThenByDescending(o => o.Id)
            .Skip(preskoci)
            .Take(stevilo)
            .ToListAsync(prekinitev);
    }

    public Task<Obvestilo?> NajdiPoIdAsync(int id, CancellationToken prekinitev)
    {
        return baza.Obvestila
            .AsNoTracking()
            .SingleOrDefaultAsync(o => o.Id == id, prekinitev);
    }

    public async Task<bool> PosodobiSporociloAsync(int id, string sporocilo, CancellationToken prekinitev)
    {
        var stevilo = await baza.Obvestila
            .Where(o => o.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(o => o.Sporocilo, sporocilo), prekinitev);

        return stevilo > 0;
    }

    public async Task<bool> OznaciPrebranoAsync(int id, bool prebrano, CancellationToken prekinitev)
    {
        var stevilo = await baza.Obvestila
            .Where(o => o.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(o => o.Prebrano, prebrano), prekinitev);

        return stevilo > 0;
    }

    public async Task<bool> IzbrisiAsync(int id, CancellationToken prekinitev)
    {
        var stevilo = await baza.Obvestila
            .Where(o => o.Id == id)
            .ExecuteDeleteAsync(prekinitev);

        return stevilo > 0;
    }

    public Task<int> IzbrisiPoUporabnikihAsync(int[] uporabnikIdji, CancellationToken prekinitev)
    {
        return baza.Obvestila
            .Where(o => uporabnikIdji.Contains(o.UporabnikId))
            .ExecuteDeleteAsync(prekinitev);
    }
}
