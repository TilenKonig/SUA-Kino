namespace Uporabniki.Dtos;

public static class PravilaPolj
{
    // Presledki ob robovih so dovoljeni, ker jih servis obreže
    public const string VzorecEmaila = @"^\s*[^@\s\p{Cc}]+@[^@\s\p{Cc}]+\s*$";

    public const int NajmanjsaDolzinaGesla = 8;
    public const int NajvecjaDolzinaGesla = 128;
}
