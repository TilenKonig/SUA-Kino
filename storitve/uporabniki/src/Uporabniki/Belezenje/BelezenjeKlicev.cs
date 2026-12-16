using System.Diagnostics;

namespace Uporabniki.Belezenje;

/// <summary>Poskrbi za Correlation-ID zahteve in zabeleži vsak klic storitve.</summary>
public class BelezenjeKlicev(RequestDelegate naslednji, ILogger<BelezenjeKlicev> dnevnik)
{
    public const string GlavaKorelacije = "Correlation-ID";
    private const int NajvecjaDolzinaKorelacije = 128;

    public async Task InvokeAsync(HttpContext kontekst)
    {
        var korelacija = PreberiKorelacijo(kontekst.Request);
        kontekst.TraceIdentifier = korelacija;

        // Ob izjemi se glave odgovora počistijo, zato jo dodamo šele tik pred pošiljanjem
        kontekst.Response.OnStarting(() =>
        {
            kontekst.Response.Headers[GlavaKorelacije] = korelacija;
            return Task.CompletedTask;
        });

        var zacetek = Stopwatch.GetTimestamp();
        // Če izjema uide, ko je odgovor že poslan, koda odgovora še kaže uspeh
        var status = StatusCodes.Status500InternalServerError;

        try
        {
            await naslednji(kontekst);
            status = kontekst.Response.StatusCode;
        }
        finally
        {
            ZabeleziKlic(kontekst, status, zacetek);
        }
    }

    private void ZabeleziKlic(HttpContext kontekst, int status, long zacetek)
    {
        if (JeSistemskaPot(kontekst.Request.Path))
            return;

        dnevnik.Log(
            Raven(status),
            "Klic storitve {Metoda} {Pot} - {Status} ({Trajanje} ms)",
            kontekst.Request.Method,
            kontekst.Request.Path,
            status,
            (int)Stopwatch.GetElapsedTime(zacetek).TotalMilliseconds);
    }

    // Vrednost pride od odjemalca in gre v loge in glave, zato sprejmemo le kratek izpisljiv ASCII
    private static string PreberiKorelacijo(HttpRequest zahteva)
    {
        var prejeta = zahteva.Headers[GlavaKorelacije].ToString();

        if (prejeta.Length is 0 or > NajvecjaDolzinaKorelacije || prejeta.Any(znak => znak is < ' ' or > '~'))
            return Guid.NewGuid().ToString();

        return prejeta;
    }

    private static bool JeSistemskaPot(PathString pot)
    {
        return pot.StartsWithSegments("/health")
            || pot.StartsWithSegments("/swagger")
            || pot.StartsWithSegments("/openapi");
    }

    private static LogLevel Raven(int status)
    {
        return status switch
        {
            >= 500 => LogLevel.Error,
            >= 400 => LogLevel.Warning,
            _ => LogLevel.Information
        };
    }
}
