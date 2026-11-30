using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Uporabniki.Config;

namespace Uporabniki.Auth;

public static class PreverjanjeZetonov
{
    public static IServiceCollection DodajPreverjanjeZetonov(this IServiceCollection storitve, Nastavitve nastavitve)
    {
        storitve
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(moznosti =>
            {
                // Trditve obdržijo dogovorjena imena iz žetona
                moznosti.MapInboundClaims = false;

                moznosti.TokenValidationParameters = new TokenValidationParameters
                {
                    IssuerSigningKey = new SymmetricSecurityKey(nastavitve.JwtKljuc),
                    ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    // Privzetih 5 minut bi potečen žeton sprejemalo predolgo
                    ClockSkew = TimeSpan.FromSeconds(30),
                    NameClaimType = JwtRegisteredClaimNames.Name,
                    RoleClaimType = Trditve.Vloga
                };
            });

        return storitve;
    }
}
