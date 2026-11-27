using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Identity;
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
        await _odjemalec.PostAsJsonAsync(Pot, new RegistracijaZahteva("Bor", "bor@primer.si", Geslo));

        var odgovor = await _odjemalec.PostAsJsonAsync(Pot, new RegistracijaZahteva("Bor", "BOR@primer.si", Geslo));

        Assert.Equal(HttpStatusCode.Conflict, odgovor.StatusCode);
    }

    [Fact]
    public async Task Registracija_HkratneZahteveUstvarijoEnegaUporabnika()
    {
        var zahteva = new RegistracijaZahteva("Cene", "cene@primer.si", Geslo);

        var odgovori = await Task.WhenAll(
            Enumerable.Range(0, 5).Select(_ => _odjemalec.PostAsJsonAsync(Pot, zahteva)));

        Assert.Single(odgovori, o => o.StatusCode == HttpStatusCode.Created);
        Assert.Equal(4, odgovori.Count(o => o.StatusCode == HttpStatusCode.Conflict));
    }

    [Theory]
    [InlineData(null, "dan@primer.si", Geslo)]
    [InlineData("   ", "dan@primer.si", Geslo)]
    [InlineData("Dan", "ni-email", Geslo)]
    [InlineData("Dan", "dan@primer.si", "kratko")]
    [InlineData("Dan", "dan@primer.si", null)]
    public async Task Registracija_NeveljavniPodatkiVrnejo400(string? ime, string? email, string? geslo)
    {
        var odgovor = await _odjemalec.PostAsJsonAsync(Pot, new { ime, email, geslo });

        Assert.Equal(HttpStatusCode.BadRequest, odgovor.StatusCode);
    }
}
