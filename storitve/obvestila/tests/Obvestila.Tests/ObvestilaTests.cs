using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Obvestila.Dtos;
using Obvestila.Models;

namespace Obvestila.Tests;

[Collection(TestnaZbirka.Ime)]
public class ObvestilaTests(TestnaAplikacija aplikacija)
{
    private const string Pot = "/obvestila";

    private readonly HttpClient _odjemalec = aplikacija.CreateClient();

    [Fact]
    public async Task Obvestila_LastnikUstvariInVidiNajnovejsaPrva()
    {
        var zeton = Zeton(101);

        var prvo = await UstvariAsync(101, " Prvo ", zeton);
        await UstvariAsync(101, "Drugo", zeton);
        await UstvariAsync(102, "Tuje", Zeton(102));

        Assert.Equal(HttpStatusCode.Created, prvo.StatusCode);

        var odgovor = await PosljiAsync(HttpMethod.Get, $"{Pot}?uporabnikId=101", zeton);
        var seznam = await odgovor.Content.ReadFromJsonAsync<List<ObvestiloOdgovor>>();

        Assert.Equal(HttpStatusCode.OK, odgovor.StatusCode);
        Assert.NotNull(seznam);
        Assert.Equal(["Drugo", "Prvo"], seznam.Select(o => o.Sporocilo));
        Assert.All(seznam, o => Assert.Equal(DateTimeKind.Utc, o.Ustvarjeno.Kind));
        Assert.Equal(await prvo.Content.ReadFromJsonAsync<ObvestiloOdgovor>(), seznam[1]);
    }

    [Fact]
    public async Task Obvestila_TujUporabnikDobi403InNicNeNastane()
    {
        var tujec = Zeton(202);

        var ustvarjanje = await UstvariAsync(201, "Vsiljeno", tujec);
        var branje = await PosljiAsync(HttpMethod.Get, $"{Pot}?uporabnikId=201", tujec);

        Assert.Equal(HttpStatusCode.Forbidden, ustvarjanje.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, branje.StatusCode);

        var lastnik = await PosljiAsync(HttpMethod.Get, $"{Pot}?uporabnikId=201", Zeton(201));

        Assert.Equal("[]", await lastnik.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Obvestila_AdminDostopaDoTujih()
    {
        var admin = Zeton(1, Vloge.Admin);

        var ustvarjanje = await UstvariAsync(301, "Od admina", admin);
        var branje = await PosljiAsync(HttpMethod.Get, $"{Pot}?uporabnikId=301", admin);

        Assert.Equal(HttpStatusCode.Created, ustvarjanje.StatusCode);
        Assert.Equal(HttpStatusCode.OK, branje.StatusCode);
    }

    [Theory]
    [InlineData("""{ "sporocilo": "Brez ID" }""")]
    [InlineData("""{ "uporabnikId": 0, "sporocilo": "Nič" }""")]
    [InlineData("""{ "uporabnikId": 401 }""")]
    [InlineData("""{ "uporabnikId": 401, "sporocilo": "   " }""")]
    [InlineData("""{ "uporabnikId": 401, "sporocilo": "a\u0000b" }""")]
    public async Task Obvestila_NeveljavnaZahtevaVrne400(string telo)
    {
        var vsebina = new StringContent(telo, Encoding.UTF8, "application/json");

        var odgovor = await PosljiAsync(HttpMethod.Post, Pot, Zeton(401), vsebina);

        Assert.Equal(HttpStatusCode.BadRequest, odgovor.StatusCode);
    }

    [Theory]
    [InlineData(Obvestilo.NajvecjaDolzinaSporocila, HttpStatusCode.Created)]
    [InlineData(Obvestilo.NajvecjaDolzinaSporocila + 1, HttpStatusCode.BadRequest)]
    public async Task Obvestila_DolzinaSporocilaJeOmejena(int dolzina, HttpStatusCode pricakovan)
    {
        var odgovor = await UstvariAsync(501, new string('a', dolzina), Zeton(501));

        Assert.Equal(pricakovan, odgovor.StatusCode);
    }

    [Theory]
    [InlineData("")]
    [InlineData("?uporabnikId=")]
    [InlineData("?uporabnikId=0")]
    [InlineData("?uporabnikId=abc")]
    public async Task Obvestila_NeveljavenIdVSeznamuVrne400(string poizvedba)
    {
        var odgovor = await PosljiAsync(HttpMethod.Get, Pot + poizvedba, Zeton(601));

        Assert.Equal(HttpStatusCode.BadRequest, odgovor.StatusCode);
    }

    [Theory]
    [InlineData("GET")]
    [InlineData("POST")]
    public async Task Obvestila_BrezVeljavnegaZetonaVrne401(string metoda)
    {
        var pot = $"{Pot}?uporabnikId=1";
        var ponarejen = Zeton(1, Vloge.Admin, "druga-skrivnost-dolga-vsaj-32-bajtov");

        var brez = await _odjemalec.SendAsync(new HttpRequestMessage(new HttpMethod(metoda), pot));
        var zNapacnim = await PosljiAsync(new HttpMethod(metoda), pot, ponarejen);

        Assert.Equal(HttpStatusCode.Unauthorized, brez.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, zNapacnim.StatusCode);
    }

    [Fact]
    public async Task Obvestila_SeznamJeRazdeljenNaStrani()
    {
        var zeton = Zeton(701);

        await UstvariAsync(701, "Prvo", zeton);
        await UstvariAsync(701, "Drugo", zeton);
        await UstvariAsync(701, "Tretje", zeton);

        var prva = await SeznamAsync(701, zeton, "&velikost=2");
        var druga = await SeznamAsync(701, zeton, "&velikost=2&stran=2");

        Assert.Equal(["Tretje", "Drugo"], prva.Select(o => o.Sporocilo));
        Assert.Equal(["Prvo"], druga.Select(o => o.Sporocilo));
    }

    [Theory]
    [InlineData("&stran=0")]
    [InlineData("&stran=1000001")]
    [InlineData("&velikost=0")]
    [InlineData("&velikost=101")]
    public async Task Obvestila_NeveljavnoStranjenjeVrne400(string poizvedba)
    {
        var odgovor = await PosljiAsync(HttpMethod.Get, $"{Pot}?uporabnikId=702{poizvedba}", Zeton(702));

        Assert.Equal(HttpStatusCode.BadRequest, odgovor.StatusCode);
    }

    [Fact]
    public async Task Obvestilo_LastnikInAdminGaPrebereta()
    {
        var ustvarjanje = await UstvariAsync(801, "Posamezno", Zeton(801));
        var ustvarjeno = await PreberiAsync(ustvarjanje);

        Assert.False(ustvarjeno.Prebrano);
        Assert.Equal($"{Pot}/{ustvarjeno.Id}", ustvarjanje.Headers.Location?.ToString());

        var lastnik = await PosljiAsync(HttpMethod.Get, $"{Pot}/{ustvarjeno.Id}", Zeton(801));
        var admin = await PosljiAsync(HttpMethod.Get, $"{Pot}/{ustvarjeno.Id}", Zeton(1, Vloge.Admin));

        Assert.Equal(ustvarjeno, await PreberiAsync(lastnik));
        Assert.Equal(ustvarjeno, await PreberiAsync(admin));
    }

    [Fact]
    public async Task Obvestilo_TujecGaNeVidiNeSpremeniInNeIzbrise()
    {
        var ustvarjeno = await PreberiAsync(await UstvariAsync(802, "Zasebno", Zeton(802)));
        var pot = $"{Pot}/{ustvarjeno.Id}";
        var tujec = Zeton(803);

        var branje = await PosljiAsync(HttpMethod.Get, pot, tujec);
        var oznaka = await PosljiAsync(HttpMethod.Put, $"{pot}/prebrano", tujec, Json(new { prebrano = true }));
        var urejanje = await PosljiAsync(HttpMethod.Put, pot, tujec, Json(new { sporocilo = "Vsiljeno" }));
        var izbris = await PosljiAsync(HttpMethod.Delete, pot, tujec);

        Assert.Equal(HttpStatusCode.NotFound, branje.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, oznaka.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, urejanje.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, izbris.StatusCode);
        Assert.Equal(ustvarjeno, await PreberiAsync(await PosljiAsync(HttpMethod.Get, pot, Zeton(802))));
    }

    [Theory]
    [InlineData("GET", "", null)]
    [InlineData("PUT", "", """{ "sporocilo": "Novo" }""")]
    [InlineData("PUT", "/prebrano", """{ "prebrano": true }""")]
    [InlineData("DELETE", "", null)]
    public async Task Obvestilo_NeobstojeceVrne404(string metoda, string pripona, string? telo)
    {
        var pot = $"{Pot}/{int.MaxValue}{pripona}";
        var vsebina = telo is null ? null : new StringContent(telo, Encoding.UTF8, "application/json");

        var odgovor = await PosljiAsync(new HttpMethod(metoda), pot, Zeton(1, Vloge.Admin), vsebina);

        Assert.Equal(HttpStatusCode.NotFound, odgovor.StatusCode);
    }

    [Fact]
    public async Task Obvestilo_SporociloSpremeniSamoAdmin()
    {
        var ustvarjeno = await PreberiAsync(await UstvariAsync(804, "Staro", Zeton(804)));
        var pot = $"{Pot}/{ustvarjeno.Id}";

        var lastnik = await PosljiAsync(HttpMethod.Put, pot, Zeton(804), Json(new { sporocilo = "Lastnik" }));
        var admin = await PosljiAsync(HttpMethod.Put, pot, Zeton(1, Vloge.Admin), Json(new { sporocilo = " Novo " }));

        Assert.Equal(HttpStatusCode.Forbidden, lastnik.StatusCode);
        Assert.Equal(ustvarjeno with { Sporocilo = "Novo" }, await PreberiAsync(admin));
    }

    [Theory]
    [InlineData("", """{ "sporocilo": "  " }""")]
    [InlineData("", "{ }")]
    [InlineData("/prebrano", "{ }")]
    [InlineData("/prebrano", """{ "prebrano": "da" }""")]
    public async Task Obvestilo_NeveljavnaPosodobitevVrne400(string pripona, string telo)
    {
        var admin = Zeton(1, Vloge.Admin);
        var ustvarjeno = await PreberiAsync(await UstvariAsync(805, "Veljavno", admin));
        var vsebina = new StringContent(telo, Encoding.UTF8, "application/json");

        var odgovor = await PosljiAsync(HttpMethod.Put, $"{Pot}/{ustvarjeno.Id}{pripona}", admin, vsebina);

        Assert.Equal(HttpStatusCode.BadRequest, odgovor.StatusCode);
    }

    [Fact]
    public async Task Obvestilo_LastnikOznaciPrebranoInNeprebrano()
    {
        var zeton = Zeton(806);
        var ustvarjeno = await PreberiAsync(await UstvariAsync(806, "Novo", zeton));
        var pot = $"{Pot}/{ustvarjeno.Id}/prebrano";

        var prebrano = await PosljiAsync(HttpMethod.Put, pot, zeton, Json(new { prebrano = true }));

        Assert.Equal(ustvarjeno with { Prebrano = true }, await PreberiAsync(prebrano));

        var neprebrano = await PosljiAsync(HttpMethod.Put, pot, zeton, Json(new { prebrano = false }));

        Assert.Equal(ustvarjeno, await PreberiAsync(neprebrano));
    }

    [Fact]
    public async Task Obvestilo_LastnikGaIzbrise()
    {
        var zeton = Zeton(807);
        var ustvarjeno = await PreberiAsync(await UstvariAsync(807, "Za izbris", zeton));
        await UstvariAsync(807, "Ostane", zeton);

        var izbris = await PosljiAsync(HttpMethod.Delete, $"{Pot}/{ustvarjeno.Id}", zeton);

        Assert.Equal(HttpStatusCode.NoContent, izbris.StatusCode);
        Assert.Equal(["Ostane"], (await SeznamAsync(807, zeton)).Select(o => o.Sporocilo));
    }

    [Fact]
    public async Task Skupinsko_AdminUstvariEnoNaPrejemnika()
    {
        var vsebina = Json(new { prejemniki = new[] { 901, 902, 901 }, sporocilo = " Vsem " });

        var odgovor = await PosljiAsync(HttpMethod.Post, $"{Pot}/skupinsko", Zeton(1, Vloge.Admin), vsebina);
        var ustvarjena = await odgovor.Content.ReadFromJsonAsync<List<ObvestiloOdgovor>>();

        Assert.Equal(HttpStatusCode.Created, odgovor.StatusCode);
        Assert.Equal([901, 902], ustvarjena!.Select(o => o.UporabnikId));
        Assert.Equal(ustvarjena![1], Assert.Single(await SeznamAsync(902, Zeton(902))));
        Assert.Equal("Vsem", ustvarjena[0].Sporocilo);
    }

    [Fact]
    public async Task Skupinsko_NavadenUporabnikDobi403()
    {
        var vsebina = Json(new { prejemniki = new[] { 903 }, sporocilo = "Vsem" });

        var odgovor = await PosljiAsync(HttpMethod.Post, $"{Pot}/skupinsko", Zeton(903), vsebina);

        Assert.Equal(HttpStatusCode.Forbidden, odgovor.StatusCode);
    }

    [Theory]
    [InlineData("""{ "sporocilo": "Brez prejemnikov" }""")]
    [InlineData("""{ "prejemniki": [], "sporocilo": "Prazno" }""")]
    [InlineData("""{ "prejemniki": [1, 0], "sporocilo": "Nič" }""")]
    [InlineData("""{ "prejemniki": [1] }""")]
    public async Task Skupinsko_NeveljavnaZahtevaVrne400(string telo)
    {
        var vsebina = new StringContent(telo, Encoding.UTF8, "application/json");

        var odgovor = await PosljiAsync(HttpMethod.Post, $"{Pot}/skupinsko", Zeton(1, Vloge.Admin), vsebina);

        Assert.Equal(HttpStatusCode.BadRequest, odgovor.StatusCode);
    }

    [Theory]
    [InlineData(PravilaPolj.NajvecjeSteviloId, HttpStatusCode.Created)]
    [InlineData(PravilaPolj.NajvecjeSteviloId + 1, HttpStatusCode.BadRequest)]
    public async Task Skupinsko_SteviloPrejemnikovJeOmejeno(int stevilo, HttpStatusCode pricakovan)
    {
        var vsebina = Json(new { prejemniki = Enumerable.Range(2000, stevilo), sporocilo = "Vsem" });

        var odgovor = await PosljiAsync(HttpMethod.Post, $"{Pot}/skupinsko", Zeton(1, Vloge.Admin), vsebina);

        Assert.Equal(pricakovan, odgovor.StatusCode);
    }

    [Fact]
    public async Task IzbrisPoUporabniku_PobriseSamoNjegovaObvestila()
    {
        var admin = Zeton(1, Vloge.Admin);
        await UstvariAsync(1001, "Prvo", admin);
        await UstvariAsync(1001, "Drugo", admin);
        await UstvariAsync(1002, "Tuje", admin);

        var izbris = await PosljiAsync(HttpMethod.Delete, $"{Pot}?uporabnikId=1001", Zeton(1001));
        var ponovno = await PosljiAsync(HttpMethod.Delete, $"{Pot}?uporabnikId=1001", Zeton(1001));

        Assert.Equal(HttpStatusCode.NoContent, izbris.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, ponovno.StatusCode);
        Assert.Empty(await SeznamAsync(1001, admin));
        Assert.Single(await SeznamAsync(1002, admin));
    }

    [Fact]
    public async Task IzbrisPoUporabniku_AdminPobriseVecHkrati()
    {
        var admin = Zeton(1, Vloge.Admin);
        await UstvariAsync(1003, "Prvo", admin);
        await UstvariAsync(1004, "Drugo", admin);

        var izbris = await PosljiAsync(HttpMethod.Delete, $"{Pot}?uporabnikId=1003&uporabnikId=1004", admin);

        Assert.Equal(HttpStatusCode.NoContent, izbris.StatusCode);
        Assert.Empty(await SeznamAsync(1003, admin));
        Assert.Empty(await SeznamAsync(1004, admin));
    }

    [Fact]
    public async Task IzbrisPoUporabniku_TujIdVSeznamuZavrneCelotenIzbris()
    {
        var admin = Zeton(1, Vloge.Admin);
        await UstvariAsync(1005, "Svoje", admin);
        await UstvariAsync(1006, "Tuje", admin);

        var odgovor = await PosljiAsync(HttpMethod.Delete, $"{Pot}?uporabnikId=1005&uporabnikId=1006", Zeton(1005));

        Assert.Equal(HttpStatusCode.Forbidden, odgovor.StatusCode);
        Assert.Single(await SeznamAsync(1005, admin));
        Assert.Single(await SeznamAsync(1006, admin));
    }

    [Theory]
    [InlineData("")]
    [InlineData("?uporabnikId=")]
    [InlineData("?uporabnikId=0")]
    [InlineData("?uporabnikId=abc")]
    public async Task IzbrisPoUporabniku_NeveljavenIdVrne400(string poizvedba)
    {
        var odgovor = await PosljiAsync(HttpMethod.Delete, Pot + poizvedba, Zeton(1, Vloge.Admin));

        Assert.Equal(HttpStatusCode.BadRequest, odgovor.StatusCode);
    }

    [Fact]
    public async Task Obvestila_PotecenZetonVrne401()
    {
        var potecen = Zeton(1, potekCezMinut: -2);

        var odgovor = await PosljiAsync(HttpMethod.Get, $"{Pot}?uporabnikId=1", potecen);

        Assert.Equal(HttpStatusCode.Unauthorized, odgovor.StatusCode);
    }

    // Enake trditve, kot jih izda storitev Uporabniki
    internal static string Zeton(
        int uporabnikId,
        string vloga = "uporabnik",
        string skrivnost = TestnaAplikacija.JwtSkrivnost,
        int potekCezMinut = 60)
    {
        var opis = new SecurityTokenDescriptor
        {
            Claims = new Dictionary<string, object> { ["sub"] = uporabnikId.ToString(), ["vloga"] = vloga },
            NotBefore = DateTime.UtcNow.AddHours(-1),
            Expires = DateTime.UtcNow.AddMinutes(potekCezMinut),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(skrivnost)),
                SecurityAlgorithms.HmacSha256)
        };

        return new JsonWebTokenHandler().CreateToken(opis);
    }

    private Task<HttpResponseMessage> UstvariAsync(int uporabnikId, string sporocilo, string zeton)
    {
        var vsebina = JsonContent.Create(new { uporabnikId, sporocilo });

        return PosljiAsync(HttpMethod.Post, Pot, zeton, vsebina);
    }

    private async Task<List<ObvestiloOdgovor>> SeznamAsync(int uporabnikId, string zeton, string dodatek = "")
    {
        var odgovor = await PosljiAsync(HttpMethod.Get, $"{Pot}?uporabnikId={uporabnikId}{dodatek}", zeton);

        Assert.Equal(HttpStatusCode.OK, odgovor.StatusCode);

        return (await odgovor.Content.ReadFromJsonAsync<List<ObvestiloOdgovor>>())!;
    }

    private static async Task<ObvestiloOdgovor> PreberiAsync(HttpResponseMessage odgovor)
    {
        Assert.True(odgovor.IsSuccessStatusCode, $"Odgovor ima kodo {(int)odgovor.StatusCode}.");

        return (await odgovor.Content.ReadFromJsonAsync<ObvestiloOdgovor>())!;
    }

    private static JsonContent Json(object vsebina)
    {
        return JsonContent.Create(vsebina);
    }

    private Task<HttpResponseMessage> PosljiAsync(
        HttpMethod metoda,
        string pot,
        string zeton,
        HttpContent? vsebina = null)
    {
        var zahteva = new HttpRequestMessage(metoda, pot) { Content = vsebina };
        zahteva.Headers.Authorization = new AuthenticationHeaderValue("Bearer", zeton);

        return _odjemalec.SendAsync(zahteva);
    }
}
