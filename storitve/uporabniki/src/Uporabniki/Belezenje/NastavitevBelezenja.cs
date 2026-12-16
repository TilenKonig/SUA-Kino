using System.Threading.Channels;

namespace Uporabniki.Belezenje;

public static class NastavitevBelezenja
{
    private const int NajvecVCakanju = 1000;

    public static IServiceCollection DodajBelezenje(this IServiceCollection storitve)
    {
        // Ob izpadu RabbitMQ obdržimo le najnovejše loge, da pomnilnik ne raste brez meje
        var vrsta = Channel.CreateBounded<ZapisLoga>(
            new BoundedChannelOptions(NajvecVCakanju) { FullMode = BoundedChannelFullMode.DropOldest });

        storitve.AddSingleton(vrsta);
        storitve.AddHttpContextAccessor();
        storitve.AddHostedService<PosiljateljLogov>();

        storitve.AddLogging(dnevniki =>
        {
            dnevniki.ClearProviders();
            dnevniki.Services.AddSingleton<ILoggerProvider, PonudnikDnevnika>();
        });

        return storitve;
    }
}
