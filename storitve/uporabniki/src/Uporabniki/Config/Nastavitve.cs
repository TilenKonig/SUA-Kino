using System.ComponentModel.DataAnnotations;
using System.Text;
using Npgsql;
using RabbitMQ.Client;
using Uporabniki.Dtos;

namespace Uporabniki.Config;

public sealed record Nastavitve(
    string PovezovalniNiz,
    byte[] JwtKljuc,
    RegistracijaZahteva? Admin,
    Uri NaslovObvestil,
    Uri? NaslovRabbitMQ)
{
    // HS256 zahteva vsaj 256-bitni ključ
    private const int NajmanjsaDolzinaKljuca = 32;
    private const int PrivzetaVrataBaze = 5432;

    public static Nastavitve Preberi(IConfiguration konfiguracija)
    {
        var povezovalniNiz = SestaviPovezovalniNiz(PreberiObvezno(konfiguracija, "DATABASE_URL"));
        var jwtKljuc = Encoding.UTF8.GetBytes(PreberiObvezno(konfiguracija, "JWT_SECRET"));

        if (jwtKljuc.Length < NajmanjsaDolzinaKljuca)
            throw new InvalidOperationException($"JWT_SECRET mora biti dolg vsaj {NajmanjsaDolzinaKljuca} bajtov.");

        var naslovObvestil = SestaviNaslovStoritve(konfiguracija, "NOTIFICATIONS_URL");

        return new Nastavitve(
            povezovalniNiz,
            jwtKljuc,
            PreberiAdmina(konfiguracija),
            naslovObvestil,
            PreberiNaslovRabbitMQ(konfiguracija));
    }

    // Brez RabbitMQ storitev deluje, logi gredo samo v konzolo
    private static Uri? PreberiNaslovRabbitMQ(IConfiguration konfiguracija)
    {
        var vrednost = konfiguracija["RABBITMQ_URL"];

        if (string.IsNullOrWhiteSpace(vrednost))
            return null;

        // Sporočilo ne vsebuje naslova, ker je v njem geslo
        const string napaka = "RABBITMQ_URL mora biti oblike amqp://uporabnik:geslo@streznik:5672.";

        if (!Uri.TryCreate(vrednost, UriKind.Absolute, out var naslov) || naslov.Scheme is not ("amqp" or "amqps"))
            throw new InvalidOperationException(napaka);

        // Knjižnica zavrne še nekatere oblike, njena napaka pa lahko vsebuje geslo
        try
        {
            _ = new ConnectionFactory { Uri = naslov };
        }
        catch (ArgumentException)
        {
            throw new InvalidOperationException(napaka);
        }

        return naslov;
    }

    private static Uri SestaviNaslovStoritve(IConfiguration konfiguracija, string ime)
    {
        var vrednost = PreberiObvezno(konfiguracija, ime);

        // Brez končne poševnice bi relativne poti odrezale zadnji del naslova
        if (!Uri.TryCreate(vrednost.TrimEnd('/') + "/", UriKind.Absolute, out var naslov)
            || (naslov.Scheme != Uri.UriSchemeHttp && naslov.Scheme != Uri.UriSchemeHttps))
        {
            throw new InvalidOperationException($"{ime} mora biti naslov oblike http://streznik:8080.");
        }

        return naslov;
    }

    // Admin ni obvezen, če pa je nastavljen, veljajo ista pravila kot pri registraciji
    private static RegistracijaZahteva? PreberiAdmina(IConfiguration konfiguracija)
    {
        var email = konfiguracija["ADMIN_EMAIL"];
        var geslo = konfiguracija["ADMIN_PASSWORD"];

        if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(geslo))
            return null;

        var admin = new RegistracijaZahteva
        {
            Ime = "Admin",
            Email = email ?? string.Empty,
            Geslo = geslo ?? string.Empty
        };

        var napake = new List<ValidationResult>();

        if (!Validator.TryValidateObject(admin, new ValidationContext(admin), napake, validateAllProperties: true))
            throw new InvalidOperationException($"ADMIN_EMAIL ali ADMIN_PASSWORD ni veljaven. {napake[0].ErrorMessage}");

        return admin;
    }

    private static string PreberiObvezno(IConfiguration konfiguracija, string ime)
    {
        var vrednost = konfiguracija[ime];

        if (string.IsNullOrWhiteSpace(vrednost))
            throw new InvalidOperationException($"Manjka nastavitev {ime}.");

        return vrednost;
    }

    // Npgsql ne razume oblike postgres://, zato jo pretvorimo
    private static string SestaviPovezovalniNiz(string databaseUrl)
    {
        // Sporočilo ne vsebuje naslova, ker je v njem geslo
        const string napaka = "DATABASE_URL mora biti oblike postgres://uporabnik:geslo@streznik:5432/baza.";

        if (!Uri.TryCreate(databaseUrl, UriKind.Absolute, out var naslov))
            throw new InvalidOperationException(napaka);

        var prijava = naslov.UserInfo.Split(':', 2);
        var baza = naslov.AbsolutePath.TrimStart('/');

        if (naslov.Scheme is not ("postgres" or "postgresql") || prijava.Length != 2 || baza.Length == 0)
            throw new InvalidOperationException(napaka);

        // Parametrov ne podpiramo, zato jih ne smemo tiho prezreti
        if (naslov.Query.Length > 0)
            throw new InvalidOperationException(napaka);

        var graditelj = new NpgsqlConnectionStringBuilder
        {
            Host = naslov.DnsSafeHost,
            Port = naslov.IsDefaultPort ? PrivzetaVrataBaze : naslov.Port,
            Database = Uri.UnescapeDataString(baza),
            Username = Uri.UnescapeDataString(prijava[0]),
            Password = Uri.UnescapeDataString(prijava[1]),
            // Kerberosa ne uporabljamo, alpine slika pa zanj nima knjižnice
            GssEncryptionMode = GssEncryptionMode.Disable
        };

        return graditelj.ConnectionString;
    }
}
