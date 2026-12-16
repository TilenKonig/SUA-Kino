using Microsoft.EntityFrameworkCore;
using Npgsql;
using Uporabniki.Data;
using Uporabniki.Models;

namespace Uporabniki.Repositories;

public class UporabnikRepozitorij(UporabnikiDbContext baza) : IUporabnikRepozitorij
{
    public async Task<bool> PoskusiDodatiAsync(Uporabnik uporabnik, CancellationToken prekinitev)
    {
        baza.Uporabniki.Add(uporabnik);

        // Unikatni indeks zanesljivo ujame tudi hkratni registraciji
        try
        {
            await baza.SaveChangesAsync(prekinitev);
            return true;
        }
        catch (DbUpdateException napaka)
            when (napaka.InnerException is PostgresException vzrok && JeZasedenEmail(vzrok))
        {
            return false;
        }
    }

    public Task<Uporabnik?> NajdiPoEmailuAsync(string email, CancellationToken prekinitev)
    {
        return baza.Uporabniki
            .AsNoTracking()
            .SingleOrDefaultAsync(u => u.Email == email, prekinitev);
    }

    public Task<Uporabnik?> NajdiPoIdAsync(int id, CancellationToken prekinitev)
    {
        return baza.Uporabniki
            .AsNoTracking()
            .SingleOrDefaultAsync(u => u.Id == id, prekinitev);
    }

    public Task<List<Uporabnik>> NajdiStranAsync(int preskoci, int stevilo, CancellationToken prekinitev)
    {
        return baza.Uporabniki
            .AsNoTracking()
            .OrderBy(u => u.Id)
            .Skip(preskoci)
            .Take(stevilo)
            .ToListAsync(prekinitev);
    }

    public async Task<IzidSpremembe> PosodobiProfilAsync(
        int id,
        string ime,
        string email,
        CancellationToken prekinitev)
    {
        // Posodobimo samo poslana polja, da ne povozimo hkratne menjave gesla
        try
        {
            var stevilo = await baza.Uporabniki
                .Where(u => u.Id == id)
                .ExecuteUpdateAsync(
                    s => s
                        .SetProperty(u => u.Ime, ime)
                        .SetProperty(u => u.Email, email),
                    prekinitev);

            if (stevilo == 0)
                return IzidSpremembe.NeObstaja;

            return IzidSpremembe.Uspeh;
        }
        catch (PostgresException napaka) when (JeZasedenEmail(napaka))
        {
            return IzidSpremembe.EmailZaseden;
        }
    }

    public async Task<bool> PosodobiGesloAsync(int id, string gesloHash, CancellationToken prekinitev)
    {
        var stevilo = await baza.Uporabniki
            .Where(u => u.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(u => u.GesloHash, gesloHash), prekinitev);

        return stevilo > 0;
    }

    public Task<int> IzbrisiAsync(int[] idji, CancellationToken prekinitev)
    {
        return baza.Uporabniki
            .Where(u => idji.Contains(u.Id))
            .ExecuteDeleteAsync(prekinitev);
    }

    private static bool JeZasedenEmail(PostgresException napaka)
    {
        return napaka is
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: UporabnikiDbContext.IndeksEmaila
        };
    }
}
