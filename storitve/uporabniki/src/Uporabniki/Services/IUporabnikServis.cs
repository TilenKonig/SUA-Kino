using Uporabniki.Dtos;

namespace Uporabniki.Services;

public interface IUporabnikServis
{
    /// <returns><c>null</c>, če je email že zaseden.</returns>
    Task<UporabnikOdgovor?> RegistrirajAsync(RegistracijaZahteva zahteva, CancellationToken prekinitev);

    /// <returns><c>null</c>, če email ali geslo nista pravilna.</returns>
    Task<PrijavaOdgovor?> PrijaviAsync(PrijavaZahteva zahteva, CancellationToken prekinitev);

    /// <returns><c>null</c>, če uporabnik ne obstaja.</returns>
    Task<UporabnikOdgovor?> NajdiAsync(int id, CancellationToken prekinitev);

    /// <summary>Ustvari admina, če uporabnika s tem emailom še ni.</summary>
    Task ZagotoviAdminaAsync(RegistracijaZahteva zahteva, CancellationToken prekinitev);
}
