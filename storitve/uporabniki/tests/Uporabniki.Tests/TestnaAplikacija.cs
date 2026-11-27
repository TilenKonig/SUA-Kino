using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Testcontainers.PostgreSql;

namespace Uporabniki.Tests;

/// <summary>Storitev, povezana na začasen Postgres v Dockerju.</summary>
public class TestnaAplikacija : WebApplicationFactory<Program>, IAsyncLifetime
{
    public const string JwtSkrivnost = "testna-skrivnost-dolga-vsaj-32-bajtov";

    public const string AdminEmail = "skrbnik@primer.si";
    public const string AdminGeslo = "skrbnisko-geslo-123";

    private const string Uporabnik = "kino";
    private const string Geslo = "geslo";
    private const string Baza = "uporabniki_db";

    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:16")
        .WithUsername(Uporabnik)
        .WithPassword(Geslo)
        .WithDatabase(Baza)
        .Build();

    public Task InitializeAsync()
    {
        return _postgres.StartAsync();
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await DisposeAsync();
        await _postgres.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder gostitelj)
    {
        var naslovBaze = $"postgres://{Uporabnik}:{Geslo}@{_postgres.Hostname}:{_postgres.GetMappedPublicPort(5432)}/{Baza}";

        gostitelj.UseSetting("DATABASE_URL", naslovBaze);
        gostitelj.UseSetting("JWT_SECRET", JwtSkrivnost);
        gostitelj.UseSetting("ADMIN_EMAIL", AdminEmail);
        gostitelj.UseSetting("ADMIN_PASSWORD", AdminGeslo);
    }
}

[CollectionDefinition(Ime)]
public class TestnaZbirka : ICollectionFixture<TestnaAplikacija>
{
    public const string Ime = "aplikacija";
}
