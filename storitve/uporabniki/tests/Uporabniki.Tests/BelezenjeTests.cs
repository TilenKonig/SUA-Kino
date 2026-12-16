using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Channels;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Uporabniki.Belezenje;
using Uporabniki.Dtos;

namespace Uporabniki.Tests;

[Collection(TestnaZbirka.Ime)]
public class BelezenjeTests
{
    private const string Glava = "Correlation-ID";
    private const string Geslo = "varno-geslo-123";

    private readonly TestnaAplikacija _aplikacija;
    private readonly HttpClient _odjemalec;

    public BelezenjeTests(TestnaAplikacija aplikacija)
    {
        _aplikacija = aplikacija;
        _odjemalec = aplikacija.CreateClient();
        aplikacija.Obvestila.Ponastavi();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("predolg-predolg-predolg-predolg-predolg-predolg-predolg-predolg-predolg-predolg-predolg-predolg-predolg-predolg-predolg-predolg-x")]
    public async Task Klic_BrezUporabnegaIdDobiNovega(string? prejet)
    {
        var odgovor = await PosljiAsync(HttpMethod.Get, "/uporabniki/1", prejet);

        var korelacija = odgovor.Headers.GetValues(Glava).Single();
        Assert.True(Guid.TryParse(korelacija, out _));

        var zapis = Assert.Single(Logi(korelacija));
        Assert.Equal("WARN", zapis.LogType);
        Assert.Equal("uporabniki", zapis.Application);
        Assert.Equal("http://localhost/uporabniki/1", zapis.Url);
        Assert.StartsWith("Klic storitve GET /uporabniki/1 - 401", zapis.Message);
    }

    [Fact]
    public async Task Prijava_PrejetiIdGreVVseLogeBrezEmailaInGesla()
    {
        var korelacija = Guid.NewGuid().ToString();
        var zahteva = new PrijavaZahteva { Email = "neznan@primer.si", Geslo = Geslo };

        var odgovor = await PosljiAsync(HttpMethod.Post, "/uporabniki/prijava", korelacija, JsonContent.Create(zahteva));

        Assert.Equal(korelacija, odgovor.Headers.GetValues(Glava).Single());

        var logi = Logi(korelacija);
        Assert.Equal(2, logi.Count);
        Assert.All(logi, zapis => Assert.DoesNotContain("neznan@primer.si", zapis.Message));
        Assert.All(logi, zapis => Assert.DoesNotContain(Geslo, zapis.Message));
    }

    [Fact]
    public async Task Registracija_ZasedenEmailNiNapaka()
    {
        var korelacija = Guid.NewGuid().ToString();
        var zahteva = new RegistracijaZahteva { Ime = "Ana", Email = "belezenje1@primer.si", Geslo = Geslo };

        await PosljiAsync(HttpMethod.Post, "/uporabniki/registracija", korelacija, JsonContent.Create(zahteva));
        await PosljiAsync(HttpMethod.Post, "/uporabniki/registracija", korelacija, JsonContent.Create(zahteva));

        Assert.DoesNotContain(Logi(korelacija), zapis => zapis.LogType == "ERROR");
    }

    [Fact]
    public async Task Izbris_PosljeObvestilomIstiId()
    {
        var (id, zeton) = await RegistrirajInPrijaviAsync("belezenje2@primer.si");
        var korelacija = Guid.NewGuid().ToString();

        var odgovor = await PosljiAsync(HttpMethod.Delete, $"/uporabniki/{id}", korelacija, zeton: zeton);

        Assert.Equal(HttpStatusCode.NoContent, odgovor.StatusCode);
        Assert.Equal(korelacija, Assert.Single(_aplikacija.Obvestila.Korelacije));
        Assert.Contains(Logi(korelacija), zapis => zapis.Message.StartsWith("Klic storitve Obvestila DELETE"));
    }

    [Fact]
    public async Task Napaka_500OhraniIdInSeZabeleziKotError()
    {
        var (id, zeton) = await RegistrirajInPrijaviAsync("belezenje3@primer.si");
        var korelacija = Guid.NewGuid().ToString();
        _aplikacija.Obvestila.Odgovor = () => throw new InvalidOperationException("Nepričakovano.");

        var odgovor = await PosljiAsync(HttpMethod.Delete, $"/uporabniki/{id}", korelacija, zeton: zeton);

        Assert.Equal(HttpStatusCode.InternalServerError, odgovor.StatusCode);
        Assert.Equal(korelacija, odgovor.Headers.GetValues(Glava).Single());
        Assert.Contains(
            Logi(korelacija),
            zapis => zapis.LogType == "ERROR" && zapis.Message.Contains("InvalidOperationException"));
    }

    [Fact]
    public async Task Klic_IzjemaKiUideSeZabeleziKot500()
    {
        var korelacija = Guid.NewGuid().ToString();
        var kontekst = new DefaultHttpContext();
        kontekst.Request.Headers[Glava] = korelacija;
        kontekst.Request.Path = "/uporabniki";

        var dostop = _aplikacija.Services.GetRequiredService<IHttpContextAccessor>();
        var dnevnik = _aplikacija.Services.GetRequiredService<ILogger<BelezenjeKlicev>>();
        var belezenje = new BelezenjeKlicev(
            _ => throw new InvalidOperationException("Odgovor je že poslan."),
            dnevnik);
        dostop.HttpContext = kontekst;

        await Assert.ThrowsAsync<InvalidOperationException>(() => belezenje.InvokeAsync(kontekst));

        var zapis = Assert.Single(Logi(korelacija));
        Assert.Equal("ERROR", zapis.LogType);
        Assert.Contains("- 500", zapis.Message);
    }

    [Fact]
    public async Task Napaka_LogVsebujeNotranjiVzrok()
    {
        var (id, zeton) = await RegistrirajInPrijaviAsync("belezenje4@primer.si");
        var korelacija = Guid.NewGuid().ToString();
        _aplikacija.Obvestila.Odgovor = () => throw new InvalidOperationException("Zunaj.", new FormatException("Znotraj."));

        await PosljiAsync(HttpMethod.Delete, $"/uporabniki/{id}", korelacija, zeton: zeton);

        Assert.Contains(Logi(korelacija), zapis => zapis.Message.Contains("Vzrok: FormatException: Znotraj."));
    }

    [Fact]
    public async Task Health_SeNeBelezi()
    {
        var korelacija = Guid.NewGuid().ToString();

        await PosljiAsync(HttpMethod.Get, "/health", korelacija);

        Assert.Empty(Logi(korelacija));
    }

    // Brez RABBITMQ_URL vrste nihče ne prazni, zato jo preberemo v testu
    private List<ZapisLoga> Logi(string korelacija)
    {
        var vrsta = _aplikacija.Services.GetRequiredService<Channel<ZapisLoga>>();
        var zapisi = new List<ZapisLoga>();

        while (vrsta.Reader.TryRead(out var zapis))
            zapisi.Add(zapis);

        return zapisi.Where(zapis => zapis.CorrelationId == korelacija).ToList();
    }

    private async Task<(int Id, string Zeton)> RegistrirajInPrijaviAsync(string email)
    {
        var registracija = await _odjemalec.PostAsJsonAsync(
            "/uporabniki/registracija",
            new RegistracijaZahteva { Ime = "Ana", Email = email, Geslo = Geslo });
        var uporabnik = await registracija.Content.ReadFromJsonAsync<UporabnikOdgovor>();

        var prijava = await _odjemalec.PostAsJsonAsync(
            "/uporabniki/prijava",
            new PrijavaZahteva { Email = email, Geslo = Geslo });
        var zeton = await prijava.Content.ReadFromJsonAsync<PrijavaOdgovor>();

        return (uporabnik!.Id, zeton!.Zeton);
    }

    private Task<HttpResponseMessage> PosljiAsync(
        HttpMethod metoda,
        string pot,
        string? korelacija,
        HttpContent? vsebina = null,
        string? zeton = null)
    {
        var zahteva = new HttpRequestMessage(metoda, pot) { Content = vsebina };

        if (korelacija is not null)
            zahteva.Headers.Add(Glava, korelacija);

        if (zeton is not null)
            zahteva.Headers.Authorization = new AuthenticationHeaderValue("Bearer", zeton);

        return _odjemalec.SendAsync(zahteva);
    }
}
