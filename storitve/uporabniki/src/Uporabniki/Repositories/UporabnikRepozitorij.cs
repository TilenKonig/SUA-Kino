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
            when (napaka.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation,
                ConstraintName: UporabnikiDbContext.IndeksEmaila
            })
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
}
