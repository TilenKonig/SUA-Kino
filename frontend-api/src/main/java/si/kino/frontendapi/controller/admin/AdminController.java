package si.kino.frontendapi.controller.admin;

import io.swagger.v3.oas.annotations.tags.Tag;
import static org.springframework.http.HttpHeaders.AUTHORIZATION;

import jakarta.validation.Valid;
import java.util.List;
import lombok.RequiredArgsConstructor;
import org.springframework.http.HttpStatus;
import org.springframework.web.bind.annotation.DeleteMapping;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.PutMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestHeader;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.ResponseStatus;
import org.springframework.web.bind.annotation.RestController;
import si.kino.frontendapi.client.FilmiClient;
import si.kino.frontendapi.client.FilmiClient.Film;
import si.kino.frontendapi.client.ObvestilaClient;
import si.kino.frontendapi.client.OceneClient;
import si.kino.frontendapi.client.ProjekcijeClient;
import si.kino.frontendapi.client.UporabnikiClient;
import si.kino.frontendapi.client.VstopniceClient;
import si.kino.frontendapi.dto.filmi.Zanr;
import si.kino.frontendapi.dto.projekcije.Dvorana;
import si.kino.frontendapi.dto.projekcije.NovaProjekcija;
import si.kino.frontendapi.dto.projekcije.Projekcija;
import si.kino.frontendapi.dto.uporabniki.Obvestilo;
import si.kino.frontendapi.dto.uporabniki.Uporabnik;
import si.kino.frontendapi.dto.vstopnice.Vstopnica;
import si.kino.frontendapi.service.AdminService;
import tools.jackson.databind.JsonNode;

// Samo vloga admin (pravilo /api/admin/** v SecurityConfig), storitve še enkrat preverijo vlogo same
@Tag(name = "Admin")
@RestController
@RequestMapping("/api/admin")
@RequiredArgsConstructor
public class AdminController {

    private final AdminService adminService;
    private final UporabnikiClient uporabnikiClient;
    private final FilmiClient filmiClient;
    private final ProjekcijeClient projekcijeClient;
    private final OceneClient oceneClient;
    private final VstopniceClient vstopniceClient;
    private final ObvestilaClient obvestilaClient;

    // ---------- uporabniki ----------

    @GetMapping("/uporabniki")
    List<Uporabnik> uporabniki(@RequestHeader(AUTHORIZATION) String auth) {
        return uporabnikiClient.vsiUporabniki(auth);
    }

    // ---------- filmi in žanri ----------

    @PostMapping("/filmi")
    @ResponseStatus(HttpStatus.CREATED)
    Film ustvariFilm(@RequestBody JsonNode zahteva, @RequestHeader(AUTHORIZATION) String auth) {
        return filmiClient.ustvariFilm(zahteva, auth);
    }

    @PutMapping("/filmi/{id}")
    Film posodobiFilm(@PathVariable Long id, @RequestBody JsonNode zahteva, @RequestHeader(AUTHORIZATION) String auth) {
        return filmiClient.posodobiFilm(id, zahteva, auth);
    }

    @DeleteMapping("/filmi/{id}")
    @ResponseStatus(HttpStatus.NO_CONTENT)
    void izbrisiFilm(@PathVariable Long id, @RequestHeader(AUTHORIZATION) String auth) {
        filmiClient.izbrisiFilm(id, auth);
    }

    @PostMapping("/zanri")
    @ResponseStatus(HttpStatus.CREATED)
    Zanr ustvariZanr(@RequestBody JsonNode zahteva, @RequestHeader(AUTHORIZATION) String auth) {
        return filmiClient.ustvariZanr(zahteva, auth);
    }

    @DeleteMapping("/zanri/{id}")
    @ResponseStatus(HttpStatus.NO_CONTENT)
    void izbrisiZanr(@PathVariable Long id, @RequestHeader(AUTHORIZATION) String auth) {
        filmiClient.izbrisiZanr(id, auth);
    }

    // ---------- dvorane ----------

    @GetMapping("/dvorane")
    List<Dvorana> dvorane(@RequestHeader(AUTHORIZATION) String auth) {
        return projekcijeClient.dvorane(auth);
    }

    @PostMapping("/dvorane")
    @ResponseStatus(HttpStatus.CREATED)
    Dvorana ustvariDvorano(@RequestBody JsonNode zahteva, @RequestHeader(AUTHORIZATION) String auth) {
        return projekcijeClient.ustvariDvorano(zahteva, auth);
    }

    @PutMapping("/dvorane/{id}")
    Dvorana posodobiDvorano(@PathVariable Long id, @RequestBody JsonNode zahteva, @RequestHeader(AUTHORIZATION) String auth) {
        return projekcijeClient.posodobiDvorano(id, zahteva, auth);
    }

    @DeleteMapping("/dvorane/{id}")
    @ResponseStatus(HttpStatus.NO_CONTENT)
    void izbrisiDvorano(@PathVariable Long id, @RequestHeader(AUTHORIZATION) String auth) {
        projekcijeClient.izbrisiDvorano(id, auth);
    }

    // ---------- projekcije ----------

    @PostMapping("/projekcije")
    @ResponseStatus(HttpStatus.CREATED)
    Projekcija ustvariProjekcijo(@Valid @RequestBody NovaProjekcija projekcija, @RequestHeader(AUTHORIZATION) String auth) {
        return adminService.ustvariProjekcijo(projekcija, auth);
    }

    @PutMapping("/projekcije/{id}")
    Projekcija posodobiProjekcijo(@PathVariable Long id, @Valid @RequestBody NovaProjekcija projekcija,
                                  @RequestHeader(AUTHORIZATION) String auth) {
        return adminService.posodobiProjekcijo(id, projekcija, auth);
    }

    @DeleteMapping("/projekcije/{id}")
    @ResponseStatus(HttpStatus.NO_CONTENT)
    void izbrisiProjekcijo(@PathVariable Long id, @RequestHeader(AUTHORIZATION) String auth) {
        projekcijeClient.izbrisiProjekcijo(id, auth);
    }

    // ---------- ocene ----------

    // telo {"skrita": true|false}
    @PutMapping("/ocene/{id}/skrita")
    JsonNode nastaviSkrito(@PathVariable Long id, @RequestBody JsonNode zahteva, @RequestHeader(AUTHORIZATION) String auth) {
        return oceneClient.nastaviSkrito(id, zahteva, auth);
    }

    @DeleteMapping("/ocene/{id}")
    @ResponseStatus(HttpStatus.NO_CONTENT)
    void izbrisiOceno(@PathVariable Long id, @RequestHeader(AUTHORIZATION) String auth) {
        oceneClient.izbrisiKotAdmin(id, auth);
    }

    // ---------- vstopnice in obvestila ----------

    @PutMapping("/vstopnice/{id}/unovci")
    Vstopnica unovci(@PathVariable Long id, @RequestHeader(AUTHORIZATION) String auth) {
        return vstopniceClient.unovci(id, auth);
    }

    @PostMapping("/obvestila")
    @ResponseStatus(HttpStatus.CREATED)
    List<Obvestilo> posljiObvestilo(@RequestBody JsonNode zahteva, @RequestHeader(AUTHORIZATION) String auth) {
        return obvestilaClient.posljiSkupinsko(zahteva, auth);
    }
}
