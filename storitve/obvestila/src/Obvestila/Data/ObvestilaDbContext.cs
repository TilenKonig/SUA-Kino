using Microsoft.EntityFrameworkCore;
using Obvestila.Models;

namespace Obvestila.Data;

public class ObvestilaDbContext(DbContextOptions<ObvestilaDbContext> moznosti) : DbContext(moznosti)
{
    public DbSet<Obvestilo> Obvestila => Set<Obvestilo>();

    protected override void OnModelCreating(ModelBuilder graditelj)
    {
        var obvestilo = graditelj.Entity<Obvestilo>();

        obvestilo.ToTable("obvestila");
        obvestilo.Property(o => o.Sporocilo).HasMaxLength(Obvestilo.NajvecjaDolzinaSporocila);

        // Seznam vedno beremo po uporabniku, urejen po času
        obvestilo.HasIndex(o => new { o.UporabnikId, o.Ustvarjeno });
    }
}
