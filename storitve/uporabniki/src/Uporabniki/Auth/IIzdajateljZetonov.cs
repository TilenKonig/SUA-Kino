using Uporabniki.Dtos;
using Uporabniki.Models;

namespace Uporabniki.Auth;

public interface IIzdajateljZetonov
{
    PrijavaOdgovor Izdaj(Uporabnik uporabnik);
}
