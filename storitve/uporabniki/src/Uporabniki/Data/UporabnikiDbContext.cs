using Microsoft.EntityFrameworkCore;
using Uporabniki.Models;

namespace Uporabniki.Data;

public class UporabnikiDbContext(DbContextOptions<UporabnikiDbContext> moznosti) : DbContext(moznosti)
{
    public const string IndeksEmaila = "IX_uporabniki_Email";

    public DbSet<Uporabnik> Uporabniki => Set<Uporabnik>();

    protected override void OnModelCreating(ModelBuilder graditelj)
    {
        var uporabnik = graditelj.Entity<Uporabnik>();

        uporabnik.ToTable("uporabniki");
        uporabnik.Property(u => u.Ime).HasMaxLength(Uporabnik.NajvecjaDolzinaImena);
        uporabnik.Property(u => u.Email).HasMaxLength(Uporabnik.NajvecjaDolzinaEmaila);
        uporabnik.Property(u => u.Vloga).HasMaxLength(Uporabnik.NajvecjaDolzinaVloge);

        uporabnik.HasIndex(u => u.Email)
            .IsUnique()
            .HasDatabaseName(IndeksEmaila);
    }
}
