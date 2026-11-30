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
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
public class ObvestilaController(IObvestiloServis obvestiloServis) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<ObvestiloOdgovor>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ObvestiloOdgovor>> Ustvari(ObvestiloZahteva zahteva, CancellationToken prekinitev)
    {
        var uporabnikId = zahteva.UporabnikId!.Value;

        if (!SmeDostopati(uporabnikId))
            return Forbid();

        var obvestilo = await obvestiloServis.UstvariAsync(uporabnikId, zahteva.Sporocilo, prekinitev);

        return Created($"/obvestila/{obvestilo.Id}", obvestilo);
    }

    [HttpPost("skupinsko")]
    [Authorize(Roles = Vloge.Admin)]
    [ProducesResponseType<IReadOnlyList<ObvestiloOdgovor>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyList<ObvestiloOdgovor>>> UstvariSkupinsko(
        SkupinskoObvestiloZahteva zahteva,
        CancellationToken prekinitev)
    {
        var obvestila = await obvestiloServis.UstvariSkupinskoAsync(
            zahteva.Prejemniki!,
            zahteva.Sporocilo,
            prekinitev);

        return StatusCode(StatusCodes.Status201Created, obvestila);
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<ObvestiloOdgovor>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyList<ObvestiloOdgovor>>> Seznam(
        [FromQuery]
        [Required(ErrorMessage = "Vnesite ID uporabnika.")]
        [Range(1, int.MaxValue, ErrorMessage = "ID uporabnika mora biti pozitivno število.")]
        int? uporabnikId,
        CancellationToken prekinitev,
        [FromQuery]
        [Range(1, PravilaPolj.NajvecjaStran, ErrorMessage = "Stran mora biti med {1} in {2}.")]
        int stran = 1,
        [FromQuery]
        [Range(1, PravilaPolj.NajvecjaVelikostStrani, ErrorMessage = "Velikost strani mora biti med {1} in {2}.")]
        int velikost = PravilaPolj.PrivzetaVelikostStrani)
    {
        if (!SmeDostopati(uporabnikId!.Value))
            return Forbid();

        var obvestila = await obvestiloServis.NajdiPoUporabnikuAsync(uporabnikId.Value, stran, velikost, prekinitev);

        return Ok(obvestila);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<ObvestiloOdgovor>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ObvestiloOdgovor>> Najdi(int id, CancellationToken prekinitev)
    {
        var obvestilo = await NajdiDostopnoAsync(id, prekinitev);

        if (obvestilo is null)
            return NotFound();

        return obvestilo;
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Vloge.Admin)]
    [ProducesResponseType<ObvestiloOdgovor>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ObvestiloOdgovor>> Posodobi(
        int id,
        SporociloZahteva zahteva,
        CancellationToken prekinitev)
    {
        var obvestilo = await obvestiloServis.PosodobiSporociloAsync(id, zahteva.Sporocilo, prekinitev);

        if (obvestilo is null)
            return NotFound();

        return obvestilo;
    }

    [HttpPut("{id:int}/prebrano")]
    [ProducesResponseType<ObvestiloOdgovor>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ObvestiloOdgovor>> OznaciPrebrano(
        int id,
        PrebranoZahteva zahteva,
        CancellationToken prekinitev)
    {
        if (await NajdiDostopnoAsync(id, prekinitev) is null)
            return NotFound();

        var obvestilo = await obvestiloServis.OznaciPrebranoAsync(id, zahteva.Prebrano!.Value, prekinitev);

        if (obvestilo is null)
            return NotFound();

        return obvestilo;
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Izbrisi(int id, CancellationToken prekinitev)
    {
        if (await NajdiDostopnoAsync(id, prekinitev) is null)
            return NotFound();

        if (!await obvestiloServis.IzbrisiAsync(id, prekinitev))
            return NotFound();

        return NoContent();
    }

    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> IzbrisiPoUporabnikih(
        [FromQuery(Name = "uporabnikId")]
        [Required(ErrorMessage = "Vnesite ID uporabnika.")]
        [SeznamId]
        int[] uporabnikIdji,
        CancellationToken prekinitev)
    {
        if (!uporabnikIdji.All(SmeDostopati))
            return Forbid();

        await obvestiloServis.IzbrisiPoUporabnikihAsync(uporabnikIdji, prekinitev);

        return NoContent();
    }

    // Tuje obvestilo je videti kot neobstoječe, da tujec ne izve, kateri ID-ji obstajajo
    private async Task<ObvestiloOdgovor?> NajdiDostopnoAsync(int id, CancellationToken prekinitev)
    {
        var obvestilo = await obvestiloServis.NajdiAsync(id, prekinitev);

        if (obvestilo is null || !SmeDostopati(obvestilo.UporabnikId))
            return null;

        return obvestilo;
    }

    private bool SmeDostopati(int uporabnikId)
    {
        var lastnik = User.HasClaim(JwtRegisteredClaimNames.Sub, uporabnikId.ToString(CultureInfo.InvariantCulture));

        return lastnik || User.IsInRole(Vloge.Admin);
    }
}
