using Microsoft.Extensions.Configuration;
using Npgsql;
using Uporabniki.Config;

namespace Uporabniki.Tests;

public class NastavitveTests
{
    private const string VeljavenNaslov = "postgres://kino:geslo@localhost:5432/uporabniki_db";
    private const string VeljavnaSkrivnost = "testna-skrivnost-dolga-vsaj-32-bajtov";

    [Fact]
    public void Preberi_PretvoriNaslovBazeVPovezovalniNiz()
    {
        var nastavitve = Preberi("postgres://kino:ge%40slo@baza/uporabniki_db", VeljavnaSkrivnost);

        var povezava = new NpgsqlConnectionStringBuilder(nastavitve.PovezovalniNiz);

        Assert.Equal("baza", povezava.Host);
        Assert.Equal(5432, povezava.Port);
        Assert.Equal("uporabniki_db", povezava.Database);
        Assert.Equal("kino", povezava.Username);
        Assert.Equal("ge@slo", povezava.Password);
    }

    [Fact]
    public void Preberi_OdstraniOklepajeNaslovaIpv6()
    {
        var nastavitve = Preberi("postgres://kino:geslo@[::1]/uporabniki_db", VeljavnaSkrivnost);

        var povezava = new NpgsqlConnectionStringBuilder(nastavitve.PovezovalniNiz);

        Assert.Equal("::1", povezava.Host);
    }

    [Theory]
    [InlineData(null, VeljavnaSkrivnost)]
    [InlineData("ni-naslov", VeljavnaSkrivnost)]
    [InlineData("http://kino:geslo@localhost/uporabniki_db", VeljavnaSkrivnost)]
    [InlineData("postgres://kino@localhost/uporabniki_db", VeljavnaSkrivnost)]
    [InlineData("postgres://kino:geslo@localhost", VeljavnaSkrivnost)]
    [InlineData(VeljavenNaslov + "?sslmode=require", VeljavnaSkrivnost)]
    [InlineData(VeljavenNaslov, null)]
    [InlineData(VeljavenNaslov, "prekratka")]
    public void Preberi_ZavrneNeveljavneNastavitve(string? databaseUrl, string? jwtSkrivnost)
    {
        Assert.Throws<InvalidOperationException>(() => Preberi(databaseUrl, jwtSkrivnost));
    }

    private static Nastavitve Preberi(string? databaseUrl, string? jwtSkrivnost)
    {
        var vrednosti = new Dictionary<string, string?>
        {
            ["DATABASE_URL"] = databaseUrl,
            ["JWT_SECRET"] = jwtSkrivnost
        };

        var konfiguracija = new ConfigurationBuilder()
            .AddInMemoryCollection(vrednosti)
            .Build();

        return Nastavitve.Preberi(konfiguracija);
    }
}
