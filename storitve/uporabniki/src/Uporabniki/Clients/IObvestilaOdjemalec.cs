namespace Uporabniki.Clients;

public interface IObvestilaOdjemalec
{
    /// <param name="avtorizacija">Glava <c>Authorization</c> uporabnika, ki zahteva izbris.</param>
    /// <returns><c>false</c>, če storitev Obvestila ne potrdi izbrisa.</returns>
    Task<bool> PoskusiIzbrisatiAsync(int[] uporabnikIdji, string avtorizacija, CancellationToken prekinitev);
}
