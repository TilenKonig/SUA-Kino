namespace Uporabniki.Models;

public class Uporabnik
{
    public const int NajvecjaDolzinaImena = 100;
    public const int NajvecjaDolzinaEmaila = 254;
    public const int NajvecjaDolzinaVloge = 20;

    public int Id { get; set; }

    public required string Ime { get; set; }

    public required string Email { get; set; }

    public string GesloHash { get; set; } = string.Empty;

    public required string Vloga { get; set; }

    public DateTime Ustvarjen { get; set; }
}
