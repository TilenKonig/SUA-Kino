using Uporabniki.Dtos;
using Uporabniki.Models;

namespace Uporabniki.Services;

public interface IUporabnikServis
{
    /// <returns><c>null</c>, če je email že zaseden.</returns>
    Task<UporabnikOdgovor?> RegistrirajAsync(RegistracijaZahteva zahteva, CancellationToken prekinitev);

    /// <returns><c>null</c>, če email ali geslo nista pravilna.</returns>
    Task<PrijavaOdgovor?> PrijaviAsync(PrijavaZahteva zahteva, CancellationToken prekinitev);

    /// <returns><c>null</c>, če uporabnik ne obstaja.</returns>
    Task<UporabnikOdgovor?> NajdiAsync(int id, CancellationToken prekinitev);

    /// <summary>Stran uporabnikov, urejena po ID-ju.</summary>
    Task<IReadOnlyList<UporabnikOdgovor>> NajdiStranAsync(int stran, int velikost, CancellationToken prekinitev);

    /// <returns>Posodobljen uporabnik je prisoten samo ob uspehu.</returns>
    Task<(IzidSpremembe Izid, UporabnikOdgovor? Uporabnik)> PosodobiProfilAsync(
        int id,
        ProfilZahteva zahteva,
        CancellationToken prekinitev);

    Task<IzidMenjaveGesla> SpremeniGesloAsync(int id, GesloZahteva zahteva, CancellationToken prekinitev);

    /// <summary>Izbriše uporabnika in njegova obvestila.</summary>
    Task<IzidIzbrisa> IzbrisiAsync(int id, string avtorizacija, CancellationToken prekinitev);

    /// <summary>Izbriše uporabnike in njihova obvestila, neobstoječe ID-je prezre.</summary>
    Task<IzidIzbrisa> IzbrisiVecAsync(int[] idji, string avtorizacija, CancellationToken prekinitev);

    /// <summary>Ustvari admina, če uporabnika s tem emailom še ni.</summary>
    Task ZagotoviAdminaAsync(RegistracijaZahteva zahteva, CancellationToken prekinitev);
}
