namespace Obvestila.Models;

public class Obvestilo
{
    public const int NajvecjaDolzinaSporocila = 500;

    public int Id { get; set; }

    public int UporabnikId { get; set; }

    public required string Sporocilo { get; set; }

    public DateTime Ustvarjeno { get; set; }

    public bool Prebrano { get; set; }
}
