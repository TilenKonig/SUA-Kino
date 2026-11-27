using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using Obvestila.Dtos;
using Obvestila.Models;
using Obvestila.Services;

namespace Obvestila.Controllers;

[ApiController]
[Route("obvestila")]
[Authorize]
[ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
public class ObvestilaController(IObvestiloServis obvestiloServis) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<ObvestiloOdgovor>(StatusCodes.Status201Created)]
    public async Task<ActionResult<ObvestiloOdgovor>> Ustvari(ObvestiloZahteva zahteva, CancellationToken prekinitev)
    {
        var uporabnikId = zahteva.UporabnikId!.Value;

        if (!SmeDostopati(uporabnikId))
            return Forbid();

        var obvestilo = await obvestiloServis.UstvariAsync(uporabnikId, zahteva.Sporocilo, prekinitev);

        return StatusCode(StatusCodes.Status201Created, obvestilo);
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<ObvestiloOdgovor>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ObvestiloOdgovor>>> Seznam(
        [FromQuery]
        [Required(ErrorMessage = "Vnesite ID uporabnika.")]
        [Range(1, int.MaxValue, ErrorMessage = "ID uporabnika mora biti pozitivno število.")]
        int? uporabnikId,
        CancellationToken prekinitev)
    {
        if (!SmeDostopati(uporabnikId!.Value))
            return Forbid();

        var obvestila = await obvestiloServis.NajdiPoUporabnikuAsync(uporabnikId.Value, prekinitev);

        return Ok(obvestila);
    }

    private bool SmeDostopati(int uporabnikId)
    {
        var lastnik = User.HasClaim(JwtRegisteredClaimNames.Sub, uporabnikId.ToString(CultureInfo.InvariantCulture));

        return lastnik || User.IsInRole(Vloge.Admin);
    }
}
