using Microsoft.Net.Http.Headers;

namespace Uporabniki.Clients;

public class ObvestilaOdjemalec(HttpClient odjemalec, ILogger<ObvestilaOdjemalec> dnevnik) : IObvestilaOdjemalec
{
    public async Task<bool> PoskusiIzbrisatiAsync(
        int[] uporabnikIdji,
        string avtorizacija,
        CancellationToken prekinitev)
    {
        var poizvedba = string.Join('&', uporabnikIdji.Select(id => $"uporabnikId={id}"));

        using var zahteva = new HttpRequestMessage(HttpMethod.Delete, $"obvestila?{poizvedba}");
        zahteva.Headers.TryAddWithoutValidation(HeaderNames.Authorization, avtorizacija);

        try
        {
            using var odgovor = await odjemalec.SendAsync(zahteva, prekinitev);

            if (odgovor.IsSuccessStatusCode)
                return true;

            dnevnik.LogWarning("Obvestila so izbris zavrnila s kodo {Koda}.", (int)odgovor.StatusCode);
            return false;
        }
        // Prekinitev brez zahteve odjemalca pomeni, da je potekel čas za odgovor
        catch (Exception napaka) when (napaka is HttpRequestException or OperationCanceledException
            && !prekinitev.IsCancellationRequested)
        {
            dnevnik.LogWarning(napaka, "Obvestila niso dosegljiva.");
            return false;
        }
    }
}
