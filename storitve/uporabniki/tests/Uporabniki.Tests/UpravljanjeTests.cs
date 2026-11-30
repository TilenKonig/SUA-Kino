using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Uporabniki.Dtos;
using Uporabniki.Models;

namespace Uporabniki.Tests;

[Collection(TestnaZbirka.Ime)]
public class UpravljanjeTests
{
    private const string Pot = "/uporabniki";
    private const string Geslo = "varno-geslo-123";
    private const string NovoGeslo = "novo-geslo-456";

    private readonly HttpClient _odjemalec;
    private readonly LaznaObvestila _obvestila;

    public UpravljanjeTests(TestnaAplikacija aplikacija)
    {
        _odjemalec = aplikacija.CreateClient();
        _obvestila = aplikacija.Obvestila;
        _obvestila.Ponastavi();
    }

    [Fact]
    public async Task Seznam_AdminDobiStraniUrejenePoId()
    {
        await RegistrirajAsync("seznam1@primer.si");
        await RegistrirajAsync("seznam2@primer.si");
        var admin = await PrijaviAdminaAsync();

        var prva = await SeznamAsync($"{Pot}?stran=1&velikost=1", admin);
        var druga = await SeznamAsync($"{Pot}?stran=2&velikost=1", admin);

        Assert.Single(prva);
        Assert.Single(druga);
        Assert.True(prva[0].Id < druga[0].Id);
    }

    [Fact]
    public async Task Seznam_NavadenUporabnikDobi403()
    {
        var (_, zeton) = await RegistrirajInPrijaviAsync("seznam3@primer.si");

        var odgovor = await PosljiAsync(HttpMethod.Get, Pot, zeton);
        var brezZetona = await _odjemalec.GetAsync(Pot);

        Assert.Equal(HttpStatusCode.Forbidden, odgovor.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, brezZetona.StatusCode);
    }

    [Theory]
    [InlineData("?stran=0")]
    [InlineData("?stran=1000001")]
    [InlineData("?velikost=0")]
    [InlineData("?velikost=101")]
    public async Task Seznam_NeveljavnoStranjenjeVrne400(string poizvedba)
    {
        var admin = await PrijaviAdminaAsync();

        var odgovor = await PosljiAsync(HttpMethod.Get, Pot + poizvedba, admin);

        Assert.Equal(HttpStatusCode.BadRequest, odgovor.StatusCode);
    }

    [Fact]
    public async Task Profil_LastnikPosodobiImeInEmail()
    {
        var (uporabnik, zeton) = await RegistrirajInPrijaviAsync("urejanje1@primer.si");
        var vsebina = new { ime = " Novo Ime ", email = " Urejen1@Primer.si ", vloga = Vloge.Admin };

        var odgovor = await PosljiAsync(HttpMethod.Put, $"{Pot}/{uporabnik.Id}", zeton, vsebina);

        Assert.Equal(HttpStatusCode.OK, odgovor.StatusCode);

        var pricakovan = new UporabnikOdgovor(uporabnik.Id, "Novo Ime", "urejen1@primer.si", Vloge.Uporabnik);

        Assert.Equal(pricakovan, await odgovor.Content.ReadFromJsonAsync<UporabnikOdgovor>());
        Assert.Equal(HttpStatusCode.OK, (await PrijavaAsync("urejen1@primer.si", Geslo)).StatusCode);
    }

    [Fact]
    public async Task Profil_ZasedenEmailVrne409()
    {
        await RegistrirajAsync("urejanje2@primer.si");
        var (uporabnik, zeton) = await RegistrirajInPrijaviAsync("urejanje3@primer.si");
        var vsebina = new { ime = "Test", email = "UREJANJE2@primer.si" };

        var odgovor = await PosljiAsync(HttpMethod.Put, $"{Pot}/{uporabnik.Id}", zeton, vsebina);

        Assert.Equal(HttpStatusCode.Conflict, odgovor.StatusCode);
    }

    [Fact]
    public async Task Profil_TujecDobi403AdminZaNeobstojecega404()
    {
        var lastnik = await RegistrirajAsync("urejanje4@primer.si");
        var (_, tujec) = await RegistrirajInPrijaviAsync("urejanje5@primer.si");
        var admin = await PrijaviAdminaAsync();
        var vsebina = new { ime = "Test", email = "urejanje6@primer.si" };

        var tuj = await PosljiAsync(HttpMethod.Put, $"{Pot}/{lastnik.Id}", tujec, vsebina);
        var neobstojec = await PosljiAsync(HttpMethod.Put, $"{Pot}/{int.MaxValue}", admin, vsebina);

        Assert.Equal(HttpStatusCode.Forbidden, tuj.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, neobstojec.StatusCode);
    }

    [Fact]
    public async Task Profil_NeveljavniPodatkiVrnejo400()
    {
        var (uporabnik, zeton) = await RegistrirajInPrijaviAsync("urejanje7@primer.si");

        var odgovor = await PosljiAsync(HttpMethod.Put, $"{Pot}/{uporabnik.Id}", zeton, new { email = "ni-email" });

        var napake = await odgovor.Content.ReadFromJsonAsync<ValidationProblemDetails>();

        Assert.Equal(HttpStatusCode.BadRequest, odgovor.StatusCode);
        Assert.Equal(["email", "ime"], napake!.Errors.Keys.Order());
    }

    [Fact]
    public async Task Geslo_MenjavaVeljaObNaslednjiPrijavi()
    {
        var (uporabnik, zeton) = await RegistrirajInPrijaviAsync("geslo1@primer.si");
        var vsebina = new { staroGeslo = Geslo, novoGeslo = NovoGeslo };

        var odgovor = await PosljiAsync(HttpMethod.Put, $"{Pot}/{uporabnik.Id}/geslo", zeton, vsebina);

        Assert.Equal(HttpStatusCode.NoContent, odgovor.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await PrijavaAsync(uporabnik.Email, Geslo)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await PrijavaAsync(uporabnik.Email, NovoGeslo)).StatusCode);
    }

    [Fact]
    public async Task Geslo_NapacnoTrenutnoVrne400InGesloOstane()
    {
        var (uporabnik, zeton) = await RegistrirajInPrijaviAsync("geslo2@primer.si");
        var vsebina = new { staroGeslo = "napacno-geslo", novoGeslo = NovoGeslo };

        var odgovor = await PosljiAsync(HttpMethod.Put, $"{Pot}/{uporabnik.Id}/geslo", zeton, vsebina);

        var napake = await odgovor.Content.ReadFromJsonAsync<ValidationProblemDetails>();

        Assert.Equal(HttpStatusCode.BadRequest, odgovor.StatusCode);
        Assert.Equal(["staroGeslo"], napake!.Errors.Keys);
        Assert.Equal(HttpStatusCode.OK, (await PrijavaAsync(uporabnik.Email, Geslo)).StatusCode);
    }

    [Fact]
    public async Task Geslo_PrekratkoNovoVrne400()
    {
        var (uporabnik, zeton) = await RegistrirajInPrijaviAsync("geslo3@primer.si");
        var vsebina = new { staroGeslo = Geslo, novoGeslo = "kratko" };

        var odgovor = await PosljiAsync(HttpMethod.Put, $"{Pot}/{uporabnik.Id}/geslo", zeton, vsebina);

        Assert.Equal(HttpStatusCode.BadRequest, odgovor.StatusCode);
    }

    [Fact]
    public async Task Geslo_AdminTujegaNeSpremeni()
    {
        var uporabnik = await RegistrirajAsync("geslo4@primer.si");
        var admin = await PrijaviAdminaAsync();
        var vsebina = new { staroGeslo = Geslo, novoGeslo = NovoGeslo };

        var odgovor = await PosljiAsync(HttpMethod.Put, $"{Pot}/{uporabnik.Id}/geslo", admin, vsebina);

        Assert.Equal(HttpStatusCode.Forbidden, odgovor.StatusCode);
    }

    [Fact]
    public async Task Izbris_LastnikIzbriseSebeInSvojaObvestila()
    {
        var (uporabnik, zeton) = await RegistrirajInPrijaviAsync("izbris1@primer.si");

        var odgovor = await PosljiAsync(HttpMethod.Delete, $"{Pot}/{uporabnik.Id}", zeton);

        Assert.Equal(HttpStatusCode.NoContent, odgovor.StatusCode);

        var zahteva = Assert.Single(_obvestila.Zahteve);

        Assert.Equal(HttpMethod.Delete, zahteva.Metoda);
        Assert.Equal($"http://obvestila.test/obvestila?uporabnikId={uporabnik.Id}", zahteva.Naslov);
        Assert.Equal($"Bearer {zeton}", zahteva.Avtorizacija);
        Assert.Equal(HttpStatusCode.Unauthorized, (await PrijavaAsync(uporabnik.Email, Geslo)).StatusCode);
    }

    [Fact]
    public async Task Izbris_TujecDobi403AdminZaNeobstojecega404BrezKlica()
    {
        var lastnik = await RegistrirajAsync("izbris2@primer.si");
        var (_, tujec) = await RegistrirajInPrijaviAsync("izbris3@primer.si");
        var admin = await PrijaviAdminaAsync();

        var tuj = await PosljiAsync(HttpMethod.Delete, $"{Pot}/{lastnik.Id}", tujec);
        var neobstojec = await PosljiAsync(HttpMethod.Delete, $"{Pot}/{int.MaxValue}", admin);

        Assert.Equal(HttpStatusCode.Forbidden, tuj.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, neobstojec.StatusCode);
        Assert.Empty(_obvestila.Zahteve);
    }

    [Theory]
    [InlineData("zavrnitev")]
    [InlineData("nedosegljivost")]
    [InlineData("prekoracitev")]
    public async Task Izbris_BrezPotrditveObvestilVrne503InUporabnikOstane(string napaka)
    {
        var (uporabnik, zeton) = await RegistrirajInPrijaviAsync($"{napaka}@primer.si");

        _obvestila.Odgovor = () => napaka switch
        {
            "zavrnitev" => new HttpResponseMessage(HttpStatusCode.Unauthorized),
            "nedosegljivost" => throw new HttpRequestException("Povezava zavrnjena."),
            _ => throw new TaskCanceledException("Potekel čas.")
        };

        var odgovor = await PosljiAsync(HttpMethod.Delete, $"{Pot}/{uporabnik.Id}", zeton);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, odgovor.StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await PrijavaAsync(uporabnik.Email, Geslo)).StatusCode);
    }

    [Fact]
    public async Task SkupinskiIzbris_AdminIzbriseVecUporabnikovZEnimKlicem()
    {
        var prvi = await RegistrirajAsync("skupinski1@primer.si");
        var drugi = await RegistrirajAsync("skupinski2@primer.si");
        var admin = await PrijaviAdminaAsync();
        var pot = $"{Pot}?id={prvi.Id}&id={drugi.Id}&id={int.MaxValue}";

        var odgovor = await PosljiAsync(HttpMethod.Delete, pot, admin);

        Assert.Equal(HttpStatusCode.NoContent, odgovor.StatusCode);

        var zahteva = Assert.Single(_obvestila.Zahteve);

        Assert.EndsWith(
            $"?uporabnikId={prvi.Id}&uporabnikId={drugi.Id}&uporabnikId={int.MaxValue}",
            zahteva.Naslov);

        foreach (var uporabnik in new[] { prvi, drugi })
        {
            var branje = await PosljiAsync(HttpMethod.Get, $"{Pot}/{uporabnik.Id}", admin);

            Assert.Equal(HttpStatusCode.NotFound, branje.StatusCode);
        }
    }

    [Fact]
    public async Task SkupinskiIzbris_NavadenUporabnikDobi403()
    {
        var (uporabnik, zeton) = await RegistrirajInPrijaviAsync("skupinski3@primer.si");

        var odgovor = await PosljiAsync(HttpMethod.Delete, $"{Pot}?id={uporabnik.Id}", zeton);

        Assert.Equal(HttpStatusCode.Forbidden, odgovor.StatusCode);
        Assert.Empty(_obvestila.Zahteve);
    }

    [Theory]
    [InlineData("")]
    [InlineData("?id=0")]
    [InlineData("?id=abc")]
    public async Task SkupinskiIzbris_NeveljavenIdVrne400(string poizvedba)
    {
        var admin = await PrijaviAdminaAsync();

        var odgovor = await PosljiAsync(HttpMethod.Delete, Pot + poizvedba, admin);

        Assert.Equal(HttpStatusCode.BadRequest, odgovor.StatusCode);
        Assert.Empty(_obvestila.Zahteve);
    }

    [Fact]
    public async Task SkupinskiIzbris_PrevecIdVrne400()
    {
        var admin = await PrijaviAdminaAsync();
        var idji = Enumerable.Range(1_000_000, PravilaPolj.NajvecjeSteviloId + 1);
        var pot = $"{Pot}?{string.Join('&', idji.Select(id => $"id={id}"))}";

        var odgovor = await PosljiAsync(HttpMethod.Delete, pot, admin);

        Assert.Equal(HttpStatusCode.BadRequest, odgovor.StatusCode);
        Assert.Empty(_obvestila.Zahteve);
    }

    private async Task<UporabnikOdgovor> RegistrirajAsync(string email)
    {
        var zahteva = new RegistracijaZahteva { Ime = "Test", Email = email, Geslo = Geslo };
        var odgovor = await _odjemalec.PostAsJsonAsync($"{Pot}/registracija", zahteva);
        var uporabnik = await odgovor.Content.ReadFromJsonAsync<UporabnikOdgovor>();

        Assert.Equal(HttpStatusCode.Created, odgovor.StatusCode);

        return uporabnik!;
    }

    private async Task<(UporabnikOdgovor Uporabnik, string Zeton)> RegistrirajInPrijaviAsync(string email)
    {
        var uporabnik = await RegistrirajAsync(email);

        return (uporabnik, await ZetonAsync(email, Geslo));
    }

    private Task<string> PrijaviAdminaAsync()
    {
        return ZetonAsync(TestnaAplikacija.AdminEmail, TestnaAplikacija.AdminGeslo);
    }

    private async Task<string> ZetonAsync(string email, string geslo)
    {
        var odgovor = await PrijavaAsync(email, geslo);
        var prijava = await odgovor.Content.ReadFromJsonAsync<PrijavaOdgovor>();

        Assert.Equal(HttpStatusCode.OK, odgovor.StatusCode);

        return prijava!.Zeton;
    }

    private Task<HttpResponseMessage> PrijavaAsync(string email, string geslo)
    {
        return _odjemalec.PostAsJsonAsync($"{Pot}/prijava", new { email, geslo });
    }

    private async Task<List<UporabnikOdgovor>> SeznamAsync(string pot, string zeton)
    {
        var odgovor = await PosljiAsync(HttpMethod.Get, pot, zeton);

        Assert.Equal(HttpStatusCode.OK, odgovor.StatusCode);

        return (await odgovor.Content.ReadFromJsonAsync<List<UporabnikOdgovor>>())!;
    }

    private Task<HttpResponseMessage> PosljiAsync(HttpMethod metoda, string pot, string zeton, object? vsebina = null)
    {
        var zahteva = new HttpRequestMessage(metoda, pot);
        zahteva.Headers.Authorization = new AuthenticationHeaderValue("Bearer", zeton);

        if (vsebina is not null)
            zahteva.Content = JsonContent.Create(vsebina);

        return _odjemalec.SendAsync(zahteva);
    }
}
