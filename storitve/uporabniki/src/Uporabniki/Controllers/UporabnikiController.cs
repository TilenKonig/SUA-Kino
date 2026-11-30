using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using Uporabniki.Dtos;
using Uporabniki.Models;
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
            return EmailZaseden();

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

    [HttpGet("{id:int}")]
    [Authorize]
    [ProducesResponseType<UporabnikOdgovor>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UporabnikOdgovor>> Najdi(int id, CancellationToken prekinitev)
    {
        // Preverimo pred branjem, da tujec ne izve, kateri ID-ji obstajajo
        if (!SmeDostopati(id))
            return Forbid();

        var uporabnik = await uporabnikServis.NajdiAsync(id, prekinitev);

        if (uporabnik is null)
            return NotFound();

        return uporabnik;
    }

    [HttpGet]
    [Authorize(Roles = Vloge.Admin)]
    [ProducesResponseType<IReadOnlyList<UporabnikOdgovor>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyList<UporabnikOdgovor>>> Seznam(
        CancellationToken prekinitev,
        [FromQuery]
        [Range(1, PravilaPolj.NajvecjaStran, ErrorMessage = "Stran mora biti med {1} in {2}.")]
        int stran = 1,
        [FromQuery]
        [Range(1, PravilaPolj.NajvecjaVelikostStrani, ErrorMessage = "Velikost strani mora biti med {1} in {2}.")]
        int velikost = PravilaPolj.PrivzetaVelikostStrani)
    {
        var uporabniki = await uporabnikServis.NajdiStranAsync(stran, velikost, prekinitev);

        return Ok(uporabniki);
    }

    [HttpPut("{id:int}")]
    [Authorize]
    [ProducesResponseType<UporabnikOdgovor>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UporabnikOdgovor>> Posodobi(
        int id,
        ProfilZahteva zahteva,
        CancellationToken prekinitev)
    {
        if (!SmeDostopati(id))
            return Forbid();

        var (izid, uporabnik) = await uporabnikServis.PosodobiProfilAsync(id, zahteva, prekinitev);

        return izid switch
        {
            IzidSpremembe.NeObstaja => NotFound(),
            IzidSpremembe.EmailZaseden => EmailZaseden(),
            _ => uporabnik!
        };
    }

    [HttpPut("{id:int}/geslo")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SpremeniGeslo(int id, GesloZahteva zahteva, CancellationToken prekinitev)
    {
        // Tudi admin tujega gesla ne spreminja, ker ne pozna trenutnega
        if (!JeLastnik(id))
            return Forbid();

        var izid = await uporabnikServis.SpremeniGesloAsync(id, zahteva, prekinitev);

        switch (izid)
        {
            case IzidMenjaveGesla.NeObstaja:
                return NotFound();
            case IzidMenjaveGesla.NapacnoGeslo:
                // 400 in ne 401, ker je žeton veljaven
                ModelState.AddModelError("staroGeslo", "Trenutno geslo ni pravilno.");
                return ValidationProblem(ModelState);
            default:
                return NoContent();
        }
    }

    [HttpDelete("{id:int}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Izbrisi(int id, CancellationToken prekinitev)
    {
        if (!SmeDostopati(id))
            return Forbid();

        var avtorizacija = Request.Headers.Authorization.ToString();
        var izid = await uporabnikServis.IzbrisiAsync(id, avtorizacija, prekinitev);

        return OdgovorIzbrisa(izid);
    }

    [HttpDelete]
    [Authorize(Roles = Vloge.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> IzbrisiVec(
        [FromQuery(Name = "id")]
        [Required(ErrorMessage = "Vnesite ID uporabnika.")]
        [SeznamId]
        int[] idji,
        CancellationToken prekinitev)
    {
        var avtorizacija = Request.Headers.Authorization.ToString();
        var izid = await uporabnikServis.IzbrisiVecAsync(idji, avtorizacija, prekinitev);

        return OdgovorIzbrisa(izid);
    }

    private IActionResult OdgovorIzbrisa(IzidIzbrisa izid)
    {
        return izid switch
        {
            IzidIzbrisa.NeObstaja => NotFound(),
            IzidIzbrisa.ObvestilaNedosegljiva => Problem(
                title: "Obvestil ni bilo mogoče izbrisati, zato uporabnik ni izbrisan. Poskusite znova.",
                statusCode: StatusCodes.Status503ServiceUnavailable),
            _ => NoContent()
        };
    }

    private ObjectResult EmailZaseden()
    {
        return Problem(title: "Uporabnik s tem emailom že obstaja.", statusCode: StatusCodes.Status409Conflict);
    }

    private bool SmeDostopati(int id)
    {
        return JeLastnik(id) || User.IsInRole(Vloge.Admin);
    }

    private bool JeLastnik(int id)
    {
        return User.HasClaim(JwtRegisteredClaimNames.Sub, id.ToString(CultureInfo.InvariantCulture));
    }
}
