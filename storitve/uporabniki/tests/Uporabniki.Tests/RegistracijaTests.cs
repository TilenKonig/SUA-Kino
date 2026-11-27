using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Uporabniki.Data;
using Uporabniki.Dtos;
using Uporabniki.Models;

namespace Uporabniki.Tests;

[Collection(TestnaZbirka.Ime)]
public class RegistracijaTests(TestnaAplikacija aplikacija)
{
    private const string Pot = "/uporabniki/registracija";
    private const string Geslo = "varno-geslo-123";

    private readonly HttpClient _odjemalec = aplikacija.CreateClient();

    [Fact]
    public async Task Registracija_UstvariUporabnika()
    {
        // Poslana vloga mora biti prezrta
        var zahteva = new { ime = " Ana ", email = " Ana@Primer.si ", geslo = Geslo, vloga = Vloge.Admin };

        var odgovor = await _odjemalec.PostAsJsonAsync(Pot, zahteva);

        Assert.Equal(HttpStatusCode.Created, odgovor.StatusCode);
        Assert.DoesNotContain("geslo", await odgovor.Content.ReadAsStringAsync(), StringComparison.OrdinalIgnoreCase);

        var ustvarjen = await odgovor.Content.ReadFromJsonAsync<UporabnikOdgovor>();

        Assert.NotNull(ustvarjen);
        Assert.Equal(new UporabnikOdgovor(ustvarjen.Id, "Ana", "ana@primer.si", Vloge.Uporabnik), ustvarjen);
        Assert.Equal($"/uporabniki/{ustvarjen.Id}", odgovor.Headers.Location?.ToString());

        await using var obseg = aplikacija.Services.CreateAsyncScope();
        var baza = obseg.ServiceProvider.GetRequiredService<UporabnikiDbContext>();
        var zgoscevalnik = obseg.ServiceProvider.GetRequiredService<IPasswordHasher<Uporabnik>>();

        var shranjen = await baza.Uporabniki.SingleAsync(u => u.Id == ustvarjen.Id);
        var preverjanje = zgoscevalnik.VerifyHashedPassword(shranjen, shranjen.GesloHash, Geslo);

        Assert.Equal(PasswordVerificationResult.Success, preverjanje);
    }

    [Fact]
    public async Task Registracija_ZasedenEmailVrne409()
    {
        await _odjemalec.PostAsJsonAsync(Pot, Zahteva("Bor", "bor@primer.si"));

        var odgovor = await _odjemalec.PostAsJsonAsync(Pot, Zahteva("Bor", "BOR@primer.si"));

        Assert.Equal(HttpStatusCode.Conflict, odgovor.StatusCode);
    }

    [Fact]
    public async Task Registracija_HkratneZahteveUstvarijoEnegaUporabnika()
    {
        var zahteva = Zahteva("Cene", "cene@primer.si");

        var odgovori = await Task.WhenAll(
            Enumerable.Range(0, 5).Select(_ => _odjemalec.PostAsJsonAsync(Pot, zahteva)));

        Assert.Single(odgovori, o => o.StatusCode == HttpStatusCode.Created);
        Assert.Equal(4, odgovori.Count(o => o.StatusCode == HttpStatusCode.Conflict));
    }

    [Theory]
    [InlineData(null, "dan@primer.si", Geslo)]
    [InlineData("   ", "dan@primer.si", Geslo)]
    [InlineData("Dan", "ni-email", Geslo)]
    [InlineData("Dan", "dan@ ", Geslo)]
    [InlineData("Dan", " @primer.si", Geslo)]
    [InlineData("Dan", "dan\0@primer.si", Geslo)]
    [InlineData("Da\0n", "dan@primer.si", Geslo)]
    [InlineData("Dan", "dan@primer.si", "kratko")]
    [InlineData("Dan", "dan@primer.si", null)]
    public async Task Registracija_NeveljavniPodatkiVrnejo400(string? ime, string? email, string? geslo)
    {
        var odgovor = await _odjemalec.PostAsJsonAsync(Pot, new { ime, email, geslo });

        Assert.Equal(HttpStatusCode.BadRequest, odgovor.StatusCode);
    }

    [Fact]
    public async Task Registracija_VrneSporocilaPoImenihPoljIzZahteve()
    {
        var odgovor = await _odjemalec.PostAsJsonAsync(Pot, new { email = "ni-email", geslo = "kratko" });

        var napake = await odgovor.Content.ReadFromJsonAsync<ValidationProblemDetails>();

        Assert.NotNull(napake);
        Assert.Equal(["email", "geslo", "ime"], napake.Errors.Keys.Order());
        Assert.Equal(["Vnesite ime."], napake.Errors["ime"]);
        Assert.Equal(["Email ni veljaven."], napake.Errors["email"]);
        Assert.Equal(["Geslo mora imeti od 8 do 128 znakov."], napake.Errors["geslo"]);
    }

    private static RegistracijaZahteva Zahteva(string ime, string email)
    {
        return new RegistracijaZahteva { Ime = ime, Email = email, Geslo = Geslo };
    }
}
