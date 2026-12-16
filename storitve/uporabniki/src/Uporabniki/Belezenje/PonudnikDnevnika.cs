using System.Globalization;
using System.Threading.Channels;

namespace Uporabniki.Belezenje;

/// <summary>Vsak zapis <see cref="ILogger"/> izpiše v konzolo, zapise ob zahtevi pa doda še v vrsto za RabbitMQ.</summary>
public sealed class PonudnikDnevnika(IHttpContextAccessor dostop, Channel<ZapisLoga> vrsta) : ILoggerProvider
{
    private const string Aplikacija = "uporabniki";

    public ILogger CreateLogger(string kategorija)
    {
        return new Dnevnik(this);
    }

    public void Dispose()
    {
    }

    private void Zapisi(LogLevel raven, string sporocilo, Exception? napaka)
    {
        var cas = DateTime.UtcNow;
        var kontekst = dostop.HttpContext;
        var url = "-";
        var korelacija = "-";

        if (kontekst is not null)
        {
            var zahteva = kontekst.Request;
            url = $"{zahteva.Scheme}://{zahteva.Host}{zahteva.PathBase}{zahteva.Path}";
            korelacija = kontekst.TraceIdentifier;
        }

        if (napaka is not null)
            sporocilo = $"{sporocilo} {Opis(napaka)}";

        var zapis = new ZapisLoga(
            cas.ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture),
            Tip(raven),
            url,
            korelacija,
            Aplikacija,
            sporocilo);

        // shortcut: sinhroni izpis; če konzola zavira zahteve, izpisuj iz vrste v ozadju
        var casIzpisa = cas.ToString("yyyy-MM-dd HH:mm:ss,fff", CultureInfo.InvariantCulture);
        Console.WriteLine($"{casIzpisa} {zapis.LogType} {url} Correlation: {korelacija} [{Aplikacija}] - <* {sporocilo} *>");

        if (napaka is not null)
            Console.WriteLine(napaka);

        // Dogodki brez zahteve (zagon, povezava z RabbitMQ) ostanejo samo v konzoli
        if (kontekst is not null)
            vrsta.Writer.TryWrite(zapis);
    }

    // Pravi vzrok, npr. napaka baze, je pogosto šele v notranji izjemi
    private static string Opis(Exception napaka)
    {
        var opis = $"{napaka.GetType().Name}: {napaka.Message}";
        var vzrok = napaka.GetBaseException();

        if (vzrok == napaka)
            return opis;

        return $"{opis} Vzrok: {vzrok.GetType().Name}: {vzrok.Message}";
    }

    private static string Tip(LogLevel raven)
    {
        return raven switch
        {
            >= LogLevel.Error => "ERROR",
            LogLevel.Warning => "WARN",
            _ => "INFO"
        };
    }

    private sealed class Dnevnik(PonudnikDnevnika ponudnik) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull
        {
            return null;
        }

        public bool IsEnabled(LogLevel logLevel)
        {
            return logLevel != LogLevel.None;
        }

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            if (IsEnabled(logLevel))
                ponudnik.Zapisi(logLevel, formatter(state, exception), exception);
        }
    }
}
