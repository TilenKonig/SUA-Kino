using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;
using Uporabniki.Clients;

namespace Uporabniki.Tests;

/// <summary>Storitev, povezana na začasen Postgres v Dockerju.</summary>
public class TestnaAplikacija : WebApplicationFactory<Program>, IAsyncLifetime
{
    // Vsaj 64 bajtov, da lahko isti ključ podpiše tudi HS512
    public const string JwtSkrivnost = "testna-skrivnost-dolga-vsaj-64-bajtov-da-zadosca-tudi-za-algoritem-hs512";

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

    public LaznaObvestila Obvestila { get; } = new();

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
        gostitelj.UseSetting("NOTIFICATIONS_URL", "http://obvestila.test");
        gostitelj.UseSetting("RABBITMQ_URL", "");

        gostitelj.ConfigureTestServices(storitve => storitve
            .AddHttpClient<IObvestilaOdjemalec, ObvestilaOdjemalec>()
            .ConfigurePrimaryHttpMessageHandler(() => Obvestila));
    }
}

[CollectionDefinition(Ime)]
public class TestnaZbirka : ICollectionFixture<TestnaAplikacija>
{
    public const string Ime = "aplikacija";
}
