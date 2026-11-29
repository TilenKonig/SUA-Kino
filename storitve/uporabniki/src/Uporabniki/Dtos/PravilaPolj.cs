namespace Uporabniki.Dtos;

public static class PravilaPolj
{
    // Presledki ob robovih so dovoljeni, ker jih servis obreže
    public const string VzorecEmaila = @"^\s*[^@\s\p{Cc}]+@[^@\s\p{Cc}]+\s*$";

    public const int NajmanjsaDolzinaGesla = 8;
    public const int NajvecjaDolzinaGesla = 128;
    public const string NapakaDolzineGesla = "Geslo mora imeti od {2} do {1} znakov.";

    public const int NajvecjeSteviloId = 100;

    // Omejitev strani prepreči prekoračitev pri računanju odmika
    public const int NajvecjaStran = 1_000_000;
    public const int PrivzetaVelikostStrani = 50;
    public const int NajvecjaVelikostStrani = 100;
}
