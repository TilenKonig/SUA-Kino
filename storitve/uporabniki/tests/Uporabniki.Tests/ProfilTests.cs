using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Uporabniki.Dtos;
using Uporabniki.Models;
using Uporabniki.Services;

namespace Uporabniki.Tests;

[Collection(TestnaZbirka.Ime)]
public class ProfilTests(TestnaAplikacija aplikacija)
{
    private const string Geslo = "varno-geslo-123";

    private readonly HttpClient _odjemalec = aplikacija.CreateClient();

    [Fact]
    public async Task Profil_LastnikVidiSvojePodatke()
    {
        var uporabnik = await RegistrirajAsync("hana@primer.si");
        var zeton = await PrijaviAsync(uporabnik.Email, Geslo);

        var odgovor = await PridobiAsync(uporabnik.Id, zeton);

        Assert.Equal(HttpStatusCode.OK, odgovor.StatusCode);
        Assert.Equal(uporabnik, await odgovor.Content.ReadFromJsonAsync<UporabnikOdgovor>());
    }

    [Fact]
    public async Task Profil_TujIdVrne403TudiCeNeObstaja()
    {
        var lastnik = await RegistrirajAsync("iva@primer.si");
        var tujec = await RegistrirajAsync("jan@primer.si");
        var zeton = await PrijaviAsync(tujec.Email, Geslo);

        var obstojec = await PridobiAsync(lastnik.Id, zeton);
        var neobstojec = await PridobiAsync(int.MaxValue, zeton);

        Assert.Equal(HttpStatusCode.Forbidden, obstojec.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, neobstojec.StatusCode);
        Assert.Equal("application/problem+json", obstojec.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Profil_AdminVidiVseInDobi404ZaNeobstojecega()
    {
        var uporabnik = await RegistrirajAsync("katja@primer.si");
        var zeton = await PrijaviAsync(TestnaAplikacija.AdminEmail, TestnaAplikacija.AdminGeslo);

        var obstojec = await PridobiAsync(uporabnik.Id, zeton);
        var neobstojec = await PridobiAsync(int.MaxValue, zeton);

        Assert.Equal(HttpStatusCode.OK, obstojec.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, neobstojec.StatusCode);
    }

    [Fact]
    public async Task Profil_BrezZetonaVrne401()
    {
        var odgovor = await _odjemalec.GetAsync("/uporabniki/1");

        Assert.Equal(HttpStatusCode.Unauthorized, odgovor.StatusCode);
        Assert.Equal("application/problem+json", odgovor.Content.Headers.ContentType?.MediaType);
    }

    [Theory]
    [InlineData("druga-skrivnost-dolga-vsaj-32-bajtov", SecurityAlgorithms.HmacSha256, 60)]
    [InlineData(TestnaAplikacija.JwtSkrivnost, SecurityAlgorithms.HmacSha256, -60)]
    [InlineData(TestnaAplikacija.JwtSkrivnost, SecurityAlgorithms.HmacSha256, -2)]
    [InlineData(TestnaAplikacija.JwtSkrivnost, SecurityAlgorithms.HmacSha512, 60)]
    [InlineData(TestnaAplikacija.JwtSkrivnost, SecurityAlgorithms.HmacSha256, null)]
    public async Task Profil_NeveljavenZetonVrne401(string skrivnost, string algoritem, int? potekCezMinut)
    {
        var zdaj = DateTime.UtcNow;
        var opis = new SecurityTokenDescriptor
        {
            Claims = new Dictionary<string, object> { ["sub"] = "1", ["vloga"] = Vloge.Admin },
            IssuedAt = zdaj.AddHours(-3),
            NotBefore = zdaj.AddHours(-3),
            Expires = potekCezMinut is null ? null : zdaj.AddMinutes(potekCezMinut.Value),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(skrivnost)),
                algoritem)
        };
        var obdelovalnik = new JsonWebTokenHandler { SetDefaultTimesOnTokenCreation = false };

        var odgovor = await PridobiAsync(1, obdelovalnik.CreateToken(opis));

        Assert.Equal(HttpStatusCode.Unauthorized, odgovor.StatusCode);
    }

    [Fact]
    public async Task Admin_ObstojecegaUporabnikaNePovisa()
    {
        var uporabnik = await RegistrirajAsync("lan@primer.si");

        await using var obseg = aplikacija.Services.CreateAsyncScope();
        var servis = obseg.ServiceProvider.GetRequiredService<IUporabnikServis>();
        var zahteva = new RegistracijaZahteva { Ime = "Admin", Email = uporabnik.Email, Geslo = "drugo-geslo-123" };

        await servis.ZagotoviAdminaAsync(zahteva, CancellationToken.None);

        Assert.Equal(uporabnik, await servis.NajdiAsync(uporabnik.Id, CancellationToken.None));
    }

    private async Task<UporabnikOdgovor> RegistrirajAsync(string email)
    {
        var zahteva = new RegistracijaZahteva { Ime = "Test", Email = email, Geslo = Geslo };
        var odgovor = await _odjemalec.PostAsJsonAsync("/uporabniki/registracija", zahteva);
        var uporabnik = await odgovor.Content.ReadFromJsonAsync<UporabnikOdgovor>();

        Assert.NotNull(uporabnik);

        return uporabnik;
    }

    private async Task<string> PrijaviAsync(string email, string geslo)
    {
        var odgovor = await _odjemalec.PostAsJsonAsync("/uporabniki/prijava", new { email, geslo });
        var prijava = await odgovor.Content.ReadFromJsonAsync<PrijavaOdgovor>();

        Assert.Equal(HttpStatusCode.OK, odgovor.StatusCode);
        Assert.NotNull(prijava);

        return prijava.Zeton;
    }

    private Task<HttpResponseMessage> PridobiAsync(int id, string zeton)
    {
        var zahteva = new HttpRequestMessage(HttpMethod.Get, $"/uporabniki/{id}");
        zahteva.Headers.Authorization = new AuthenticationHeaderValue("Bearer", zeton);

        return _odjemalec.SendAsync(zahteva);
    }
}
