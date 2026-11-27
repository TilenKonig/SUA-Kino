using Microsoft.AspNetCore.Mvc;
using Uporabniki.Dtos;
using Uporabniki.Services;

namespace Uporabniki.Controllers;

[ApiController]
[Route("uporabniki")]
public class UporabnikiController(IUporabnikServis uporabnikServis) : ControllerBase
{
    [HttpPost("registracija")]
    [ProducesResponseType<UporabnikOdgovor>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UporabnikOdgovor>> Registriraj(
        RegistracijaZahteva zahteva,
        CancellationToken prekinitev)
    {
        var uporabnik = await uporabnikServis.RegistrirajAsync(zahteva, prekinitev);

        if (uporabnik is null)
            return Problem(title: "Uporabnik s tem emailom že obstaja.", statusCode: StatusCodes.Status409Conflict);

        return Created($"/uporabniki/{uporabnik.Id}", uporabnik);
    }

    [HttpPost("prijava")]
    [ResponseCache(NoStore = true)]
    [ProducesResponseType<PrijavaOdgovor>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<PrijavaOdgovor>> Prijavi(
        PrijavaZahteva zahteva,
        CancellationToken prekinitev)
    {
        var prijava = await uporabnikServis.PrijaviAsync(zahteva, prekinitev);

        if (prijava is null)
            return Problem(title: "Napačen email ali geslo.", statusCode: StatusCodes.Status401Unauthorized);

        return prijava;
    }
}
