namespace Obvestila.Dtos;

public sealed record ObvestiloOdgovor(int Id, int UporabnikId, string Sporocilo, DateTime Ustvarjeno, bool Prebrano);
