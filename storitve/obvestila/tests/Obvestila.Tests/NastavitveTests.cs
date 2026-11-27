using Microsoft.Extensions.Configuration;
using Npgsql;
using Obvestila.Config;

namespace Obvestila.Tests;

public class NastavitveTests
{
    private const string VeljavenNaslov = "postgres://kino:geslo@localhost:5432/obvestila_db";
    private const string VeljavnaSkrivnost = "testna-skrivnost-dolga-vsaj-32-bajtov";

    [Fact]
    public void Preberi_PretvoriNaslovBazeVPovezovalniNiz()
    {
        var nastavitve = Preberi("postgres://kino:ge%40slo@baza/obvestila_db", VeljavnaSkrivnost);

        var povezava = new NpgsqlConnectionStringBuilder(nastavitve.PovezovalniNiz);

        Assert.Equal("baza", povezava.Host);
        Assert.Equal(5432, povezava.Port);
        Assert.Equal("obvestila_db", povezava.Database);
        Assert.Equal("kino", povezava.Username);
        Assert.Equal("ge@slo", povezava.Password);
    }

    [Theory]
    [InlineData(null, VeljavnaSkrivnost)]
    [InlineData("ni-naslov", VeljavnaSkrivnost)]
    [InlineData("http://kino:geslo@localhost/obvestila_db", VeljavnaSkrivnost)]
    [InlineData("postgres://kino@localhost/obvestila_db", VeljavnaSkrivnost)]
    [InlineData("postgres://kino:geslo@localhost", VeljavnaSkrivnost)]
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
