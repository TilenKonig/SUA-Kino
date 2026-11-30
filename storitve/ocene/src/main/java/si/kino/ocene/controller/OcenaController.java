package si.kino.ocene.controller;

import static org.springframework.http.HttpStatus.*;

import io.swagger.v3.oas.annotations.tags.Tag;
import jakarta.validation.Valid;
import java.util.List;
import java.util.stream.Collectors;
import lombok.RequiredArgsConstructor;
import org.springframework.security.core.annotation.AuthenticationPrincipal;
import org.springframework.security.oauth2.jwt.Jwt;
import org.springframework.web.bind.annotation.*;
import org.springframework.web.server.ResponseStatusException;
import si.kino.ocene.client.FilmClient;
import si.kino.ocene.dto.NovaOcena;
import si.kino.ocene.dto.Povzetek;
import si.kino.ocene.dto.PovzetekFilma;
import si.kino.ocene.dto.ZahtevaPovzetkov;
import si.kino.ocene.dto.VidnostOcene;
import si.kino.ocene.dto.SpremembaOcene;
import si.kino.ocene.model.Ocena;
import si.kino.ocene.repository.OcenaRepository;

@Tag(name = "Ocene")
@RestController
@RequiredArgsConstructor
public class OcenaController {

    private final OcenaRepository repozitorij;
    private final FilmClient filmClient;

    @GetMapping("/health")
    String health() {
        return "OK";
    }

    @GetMapping("/ocene")
    List<Ocena> ocene(@RequestParam Long filmId) {
        return repozitorij.findByFilmIdAndSkritaFalseOrderByUstvarjenaDesc(filmId);
    }

    @GetMapping("/ocene/povzetek")
    Povzetek povzetek(@RequestParam Long filmId) {
        return repozitorij.povzetek(filmId);
    }

    @PostMapping("/ocene/povzetki")
    List<PovzetekFilma> povzetki(@Valid @RequestBody ZahtevaPovzetkov vnos) {
        var najdeni = repozitorij.povzetki(vnos.filmIds()).stream()
                .collect(Collectors.toMap(PovzetekFilma::filmId, p -> p));
        // filmi brez ocen dobijo 0, da je v odgovoru vsak zahtevan film
        return vnos.filmIds().stream().distinct()
                .map(id -> najdeni.getOrDefault(id, new PovzetekFilma(id, 0.0, 0L)))
                .toList();
    }

    @PostMapping("/ocene")
    @ResponseStatus(CREATED)
    Ocena ustvari(@Valid @RequestBody NovaOcena vnos, @AuthenticationPrincipal Jwt zeton) {
        if (!filmClient.filmObstaja(vnos.filmId(), zeton.getTokenValue())) {
            throw new ResponseStatusException(NOT_FOUND, "Film ne obstaja.");
        }
        var ocena = new Ocena();
        ocena.setFilmId(vnos.filmId());
        ocena.setUporabnikId(uporabnikId(zeton));
        ocena.setOcena(vnos.ocena());
        ocena.setKomentar(vnos.komentar());
        return repozitorij.save(ocena);
    }

    @PutMapping("/ocene/{id}")
    Ocena spremeni(@PathVariable Long id, @Valid @RequestBody SpremembaOcene vnos, @AuthenticationPrincipal Jwt zeton) {
        var ocena = mojaOcena(id, zeton);
        ocena.setOcena(vnos.ocena());
        ocena.setKomentar(vnos.komentar());
        return repozitorij.save(ocena);
    }

    @DeleteMapping("/ocene/{id}")
    @ResponseStatus(NO_CONTENT)
    void izbrisi(@PathVariable Long id, @AuthenticationPrincipal Jwt zeton) {
        repozitorij.delete(mojaOcena(id, zeton));
    }

    @PutMapping("/admin/ocene/{id}/skrita")
    Ocena skrij(@PathVariable Long id, @Valid @RequestBody VidnostOcene vnos) {
        var ocena = najdi(id);
        ocena.setSkrita(vnos.skrita());
        return repozitorij.save(ocena);
    }

    @DeleteMapping("/admin/ocene/{id}")
    @ResponseStatus(NO_CONTENT)
    void izbrisiKotAdmin(@PathVariable Long id) {
        repozitorij.delete(najdi(id));
    }

    private Ocena najdi(Long id) {
        return repozitorij.findById(id)
                .orElseThrow(() -> new ResponseStatusException(NOT_FOUND, "Ocena ne obstaja."));
    }

    private Ocena mojaOcena(Long id, Jwt zeton) {
        var ocena = najdi(id);
        if (!ocena.getUporabnikId().equals(uporabnikId(zeton))) {
            throw new ResponseStatusException(FORBIDDEN, "Spreminjate lahko samo svoje ocene.");
        }
        return ocena;
    }

    private static Long uporabnikId(Jwt zeton) {
        return Long.valueOf(zeton.getSubject());
    }
}
