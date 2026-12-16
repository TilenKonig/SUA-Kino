using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Channels;
using Microsoft.Extensions.DependencyInjection;
using Obvestila.Belezenje;

namespace Obvestila.Tests;

[Collection(TestnaZbirka.Ime)]
public class BelezenjeTests(TestnaAplikacija aplikacija)
{
    private const string Glava = "Correlation-ID";

    private readonly HttpClient _odjemalec = aplikacija.CreateClient();

    [Fact]
    public async Task Ustvarjanje_ZabeleziDogodekInKlicZIstimId()
    {
        var korelacija = Guid.NewGuid().ToString();
        var zahteva = new HttpRequestMessage(HttpMethod.Post, "/obvestila")
        {
            Content = JsonContent.Create(new { uporabnikId = 901, sporocilo = "Pozdrav" })
        };
        zahteva.Headers.Add(Glava, korelacija);
        zahteva.Headers.Authorization = new AuthenticationHeaderValue("Bearer", ObvestilaTests.Zeton(901));

        var odgovor = await _odjemalec.SendAsync(zahteva);

        Assert.Equal(HttpStatusCode.Created, odgovor.StatusCode);
        Assert.Equal(korelacija, odgovor.Headers.GetValues(Glava).Single());

        var logi = Logi(korelacija);
        Assert.All(logi, zapis => Assert.Equal(("INFO", "obvestila"), (zapis.LogType, zapis.Application)));
        Assert.All(logi, zapis => Assert.Equal("http://localhost/obvestila", zapis.Url));
        Assert.Collection(
            logi,
            zapis => Assert.Equal("Ustvarjena obvestila za uporabnike 901.", zapis.Message),
            zapis => Assert.StartsWith("Klic storitve POST /obvestila - 201", zapis.Message));
    }

    // Brez RABBITMQ_URL vrste nihče ne prazni, zato jo preberemo v testu
    private List<ZapisLoga> Logi(string korelacija)
    {
        var vrsta = aplikacija.Services.GetRequiredService<Channel<ZapisLoga>>();
        var zapisi = new List<ZapisLoga>();

        while (vrsta.Reader.TryRead(out var zapis))
            zapisi.Add(zapis);

        return zapisi.Where(zapis => zapis.CorrelationId == korelacija).ToList();
    }
}
