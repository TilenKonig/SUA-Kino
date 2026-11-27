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

    // Enake trditve, kot jih izda storitev Uporabniki
    private static string Zeton(
        int uporabnikId,
        string vloga = "uporabnik",
        string skrivnost = TestnaAplikacija.JwtSkrivnost)
    {
        var opis = new SecurityTokenDescriptor
        {
            Claims = new Dictionary<string, object> { ["sub"] = uporabnikId.ToString(), ["vloga"] = vloga },
            Expires = DateTime.UtcNow.AddHours(1),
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
