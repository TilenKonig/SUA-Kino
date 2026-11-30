namespace Obvestila.Dtos;

public static class PravilaPolj
{
    public const int NajvecjeSteviloId = 100;

    // Omejitev strani prepreči prekoračitev pri računanju odmika
    public const int NajvecjaStran = 1_000_000;
    public const int PrivzetaVelikostStrani = 50;
    public const int NajvecjaVelikostStrani = 100;
}
