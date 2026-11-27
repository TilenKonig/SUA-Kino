using System.Globalization;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Uporabniki.Config;
using Uporabniki.Dtos;
using Uporabniki.Models;

namespace Uporabniki.Auth;

public class IzdajateljZetonov(Nastavitve nastavitve) : IIzdajateljZetonov
{
    private static readonly TimeSpan VeljavnostZetona = TimeSpan.FromHours(2);

    private readonly JsonWebTokenHandler _obdelovalnik = new();
    private readonly SigningCredentials _podpis = new(
        new SymmetricSecurityKey(nastavitve.JwtKljuc),
        SecurityAlgorithms.HmacSha256);

    public PrijavaOdgovor Izdaj(Uporabnik uporabnik)
    {
        var izdan = DateTime.UtcNow;
        var potece = izdan.Add(VeljavnostZetona);

        // Imena trditev so dogovorjena za vse storitve
        var opis = new SecurityTokenDescriptor
        {
            Claims = new Dictionary<string, object>
            {
                [JwtRegisteredClaimNames.Sub] = uporabnik.Id.ToString(CultureInfo.InvariantCulture),
                [JwtRegisteredClaimNames.Name] = uporabnik.Ime,
                [Trditve.Vloga] = uporabnik.Vloga
            },
            IssuedAt = izdan,
            Expires = potece,
            SigningCredentials = _podpis
        };

        return new PrijavaOdgovor(_obdelovalnik.CreateToken(opis), potece);
    }
}
