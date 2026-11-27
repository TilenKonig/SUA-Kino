using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Uporabniki.Dtos;
using Uporabniki.Models;

namespace Uporabniki.Tests;

[Collection(TestnaZbirka.Ime)]
public class PrijavaTests(TestnaAplikacija aplikacija)
{
    private const string Pot = "/uporabniki/prijava";
    private const string Geslo = "varno-geslo-123";

    private readonly HttpClient _odjemalec = aplikacija.CreateClient();

    [Fact]
    public async Task Prijava_VrneVeljavenZeton()
    {
        var registracija = await RegistrirajAsync("Eva", "eva@primer.si");
        var uporabnik = await registracija.Content.ReadFromJsonAsync<UporabnikOdgovor>();
        Assert.NotNull(uporabnik);

        var odgovor = await _odjemalec.PostAsJsonAsync(Pot, new { email = " EVA@primer.si ", geslo = Geslo });

        Assert.Equal(HttpStatusCode.OK, odgovor.StatusCode);
        Assert.True(odgovor.Headers.CacheControl?.NoStore);

        var prijava = await odgovor.Content.ReadFromJsonAsync<PrijavaOdgovor>();
        Assert.NotNull(prijava);

        var preverjanje = await new JsonWebTokenHandler().ValidateTokenAsync(prijava.Zeton, new TokenValidationParameters
        {
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(TestnaAplikacija.JwtSkrivnost)),
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ValidateIssuer = false,
            ValidateAudience = false
        });

        Assert.True(preverjanje.IsValid, preverjanje.Exception?.Message);

        var zeton = (JsonWebToken)preverjanje.SecurityToken;

        Assert.Equal(uporabnik.Id.ToString(), zeton.Subject);
        Assert.Equal("Eva", zeton.GetClaim("name").Value);
        Assert.Equal(Vloge.Uporabnik, zeton.GetClaim("vloga").Value);
        Assert.Equal(TimeSpan.FromHours(2), zeton.ValidTo - zeton.IssuedAt);
        Assert.Equal(zeton.ValidTo, prijava.Potece, TimeSpan.FromSeconds(1));
    }

    [Theory]
    [InlineData("filip@primer.si", "napacno-geslo")]
    [InlineData("neznan@primer.si", Geslo)]
    public async Task Prijava_NapacniPodatkiVrnejo401ZEnakimSporocilom(string email, string geslo)
    {
        await RegistrirajAsync("Filip", "filip@primer.si");

        var odgovor = await _odjemalec.PostAsJsonAsync(Pot, new { email, geslo });

        Assert.Equal(HttpStatusCode.Unauthorized, odgovor.StatusCode);

        var napaka = await odgovor.Content.ReadFromJsonAsync<ProblemDetails>();

        Assert.Equal("Napačen email ali geslo.", napaka?.Title);
    }

    [Theory]
    [InlineData(null, Geslo)]
    [InlineData("ni-email", Geslo)]
    [InlineData("gal\0@primer.si", Geslo)]
    [InlineData("gal@primer.si", null)]
    [InlineData("gal@primer.si", "")]
    public async Task Prijava_NeveljavniPodatkiVrnejo400(string? email, string? geslo)
    {
        var odgovor = await _odjemalec.PostAsJsonAsync(Pot, new { email, geslo });

        Assert.Equal(HttpStatusCode.BadRequest, odgovor.StatusCode);
    }

    private Task<HttpResponseMessage> RegistrirajAsync(string ime, string email)
    {
        var zahteva = new RegistracijaZahteva { Ime = ime, Email = email, Geslo = Geslo };

        return _odjemalec.PostAsJsonAsync("/uporabniki/registracija", zahteva);
    }
}
