using System.Text.Json;
using System.Threading.Channels;
using RabbitMQ.Client;
using Uporabniki.Config;

namespace Uporabniki.Belezenje;

/// <summary>V ozadju prazni vrsto logov v RabbitMQ, da zahteve ne čakajo na posrednika.</summary>
public class PosiljateljLogov(
    Nastavitve nastavitve,
    Channel<ZapisLoga> vrsta,
    ILogger<PosiljateljLogov> dnevnik) : BackgroundService
{
    private const string Izmenjevalnik = "kino.logs";
    private static readonly TimeSpan PremorPredPonovnimPoskusom = TimeSpan.FromSeconds(5);

    // shortcut: logi, ki ob zaustavitvi še čakajo, se izgubijo; po potrebi jih pred izhodom izprazni
    protected override async Task ExecuteAsync(CancellationToken prekinitev)
    {
        if (nastavitve.NaslovRabbitMQ is null)
        {
            dnevnik.LogWarning("RABBITMQ_URL ni nastavljen, logi se izpisujejo samo v konzolo.");
            return;
        }

        var tovarna = new ConnectionFactory { Uri = nastavitve.NaslovRabbitMQ, AutomaticRecoveryEnabled = false };

        // Neposlan log počaka na novo povezavo
        ZapisLoga? neposlan = null;

        while (!prekinitev.IsCancellationRequested)
        {
            try
            {
                await using var povezava = await tovarna.CreateConnectionAsync(prekinitev);
                await using var kanal = await povezava.CreateChannelAsync(
                    new CreateChannelOptions(
                        publisherConfirmationsEnabled: true,
                        publisherConfirmationTrackingEnabled: true),
                    prekinitev);
                await kanal.ExchangeDeclareAsync(
                    Izmenjevalnik,
                    ExchangeType.Fanout,
                    durable: true,
                    cancellationToken: prekinitev);

                while (true)
                {
                    neposlan ??= await vrsta.Reader.ReadAsync(prekinitev);
                    await PosljiAsync(kanal, neposlan, prekinitev);
                    neposlan = null;
                }
            }
            catch (Exception napaka) when (!prekinitev.IsCancellationRequested)
            {
                dnevnik.LogWarning("Logov ni mogoče poslati v RabbitMQ: {Vzrok}", napaka.Message);
                await Task.Delay(PremorPredPonovnimPoskusom, prekinitev);
            }
        }
    }

    private static async Task PosljiAsync(IChannel kanal, ZapisLoga zapis, CancellationToken prekinitev)
    {
        var lastnosti = new BasicProperties
        {
            Persistent = true,
            ContentType = "application/json",
            ContentEncoding = "utf-8",
            CorrelationId = zapis.CorrelationId,
            AppId = zapis.Application
        };
        var vsebina = JsonSerializer.SerializeToUtf8Bytes(zapis, JsonSerializerOptions.Web);

        await kanal.BasicPublishAsync(Izmenjevalnik, string.Empty, false, lastnosti, vsebina, prekinitev);
    }
}
