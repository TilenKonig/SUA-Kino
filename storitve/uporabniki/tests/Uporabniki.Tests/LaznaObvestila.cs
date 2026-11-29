using System.Net;

namespace Uporabniki.Tests;

/// <summary>Nadomešča storitev Obvestila in si zapomni prejete zahteve.</summary>
public sealed class LaznaObvestila : HttpMessageHandler
{
    public List<(HttpMethod Metoda, string Naslov, string? Avtorizacija)> Zahteve { get; } = [];

    public Func<HttpResponseMessage> Odgovor { get; set; } = Uspeh;

    public void Ponastavi()
    {
        Zahteve.Clear();
        Odgovor = Uspeh;
    }

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage zahteva,
        CancellationToken prekinitev)
    {
        Zahteve.Add((zahteva.Method, zahteva.RequestUri!.ToString(), zahteva.Headers.Authorization?.ToString()));

        return Task.FromResult(Odgovor());
    }

    private static HttpResponseMessage Uspeh()
    {
        return new HttpResponseMessage(HttpStatusCode.NoContent);
    }
}
