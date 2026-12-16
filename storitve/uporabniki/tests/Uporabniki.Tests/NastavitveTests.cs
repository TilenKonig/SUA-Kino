using Microsoft.Extensions.Configuration;
using Npgsql;
using Uporabniki.Config;

namespace Uporabniki.Tests;

public class NastavitveTests
{
    private const string VeljavenNaslov = "postgres://kino:geslo@localhost:5432/uporabniki_db";
    private const string VeljavnaSkrivnost = "testna-skrivnost-dolga-vsaj-32-bajtov";
    private const string VeljavenNaslovObvestil = "http://obvestila:8080";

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

    [Theory]
    [InlineData(null, null, false)]
    [InlineData("", "", false)]
    [InlineData("admin@primer.si", "dovolj-dolgo-geslo", true)]
    public void Preberi_AdminJeNeobvezen(string? email, string? geslo, bool pricakovan)
    {
        var nastavitve = Preberi(VeljavenNaslov, VeljavnaSkrivnost, email, geslo);

        Assert.Equal(pricakovan, nastavitve.Admin is not null);
    }

    [Theory]
    [InlineData("admin@primer.si", null)]
    [InlineData(null, "dovolj-dolgo-geslo")]
    [InlineData("ni-email", "dovolj-dolgo-geslo")]
    [InlineData("admin@primer.si", "kratko")]
    public void Preberi_ZavrneNeveljavnegaAdmina(string? email, string? geslo)
    {
        Assert.Throws<InvalidOperationException>(() => Preberi(VeljavenNaslov, VeljavnaSkrivnost, email, geslo));
    }

    [Theory]
    [InlineData("http://obvestila:8080", "http://obvestila:8080/")]
    [InlineData("https://primer.si/api", "https://primer.si/api/")]
    public void Preberi_NaslovObvestilDobiKoncnoPosevnico(string naslov, string pricakovan)
    {
        var nastavitve = Preberi(VeljavenNaslov, VeljavnaSkrivnost, naslovObvestil: naslov);

        Assert.Equal(pricakovan, nastavitve.NaslovObvestil.ToString());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("obvestila")]
    [InlineData("obvestila:8080")]
    [InlineData("ftp://obvestila")]
    public void Preberi_ZavrneNeveljavenNaslovObvestil(string? naslov)
    {
        Assert.Throws<InvalidOperationException>(
            () => Preberi(VeljavenNaslov, VeljavnaSkrivnost, naslovObvestil: naslov));
    }

    // Vse to mora ustaviti storitev ob zagonu in ne sme razkriti gesla
    [Theory]
    [InlineData("rabbitmq:5672")]
    [InlineData("http://kino:xw7@rabbitmq:5672")]
    [InlineData("amqp://kino:xw7@rabbitmq:5672/prva/druga")]
    public void Preberi_ZavrneNeveljavenNaslovRabbitMQ(string naslov)
    {
        var napaka = Assert.Throws<InvalidOperationException>(
            () => Preberi(VeljavenNaslov, VeljavnaSkrivnost, naslovRabbitMQ: naslov));

        Assert.DoesNotContain("xw7", napaka.Message);
        Assert.Null(napaka.InnerException);
    }

    private static Nastavitve Preberi(
        string? databaseUrl,
        string? jwtSkrivnost,
        string? adminEmail = null,
        string? adminGeslo = null,
        string? naslovObvestil = VeljavenNaslovObvestil,
        string? naslovRabbitMQ = null)
    {
        var vrednosti = new Dictionary<string, string?>
        {
            ["DATABASE_URL"] = databaseUrl,
            ["JWT_SECRET"] = jwtSkrivnost,
            ["ADMIN_EMAIL"] = adminEmail,
            ["ADMIN_PASSWORD"] = adminGeslo,
            ["NOTIFICATIONS_URL"] = naslovObvestil,
            ["RABBITMQ_URL"] = naslovRabbitMQ
        };

        var konfiguracija = new ConfigurationBuilder()
            .AddInMemoryCollection(vrednosti)
            .Build();

        return Nastavitve.Preberi(konfiguracija);
    }
}
