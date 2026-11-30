package si.kino.ocene.controller;

import static org.springframework.http.HttpStatus.*;

import io.swagger.v3.oas.annotations.tags.Tag;
import jakarta.validation.Valid;
import java.util.List;
import lombok.RequiredArgsConstructor;
import org.springframework.security.core.annotation.AuthenticationPrincipal;
import org.springframework.security.oauth2.jwt.Jwt;
import org.springframework.web.bind.annotation.*;
import org.springframework.web.server.ResponseStatusException;
import si.kino.ocene.dto.NovaOcena;
import si.kino.ocene.dto.Povzetek;
import si.kino.ocene.dto.SpremembaOcene;
import si.kino.ocene.model.Ocena;
import si.kino.ocene.repository.OcenaRepository;

@Tag(name = "Ocene")
@RestController
@RequiredArgsConstructor
public class OcenaController {

    private final OcenaRepository repozitorij;

    @GetMapping("/health")
    String health() {
        return "OK";
    }

    @GetMapping("/ocene")
    List<Ocena> ocene(@RequestParam Long filmId) {
        return repozitorij.findByFilmIdOrderByUstvarjenaDesc(filmId);
    }

    @GetMapping("/ocene/povzetek")
    Povzetek povzetek(@RequestParam Long filmId) {
        return repozitorij.povzetek(filmId);
    }

    @PostMapping("/ocene")
    @ResponseStatus(CREATED)
    Ocena ustvari(@Valid @RequestBody NovaOcena vnos, @AuthenticationPrincipal Jwt zeton) {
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

    private Ocena mojaOcena(Long id, Jwt zeton) {
        var ocena = repozitorij.findById(id)
                .orElseThrow(() -> new ResponseStatusException(NOT_FOUND, "Ocena ne obstaja."));
        if (!ocena.getUporabnikId().equals(uporabnikId(zeton))) {
            throw new ResponseStatusException(FORBIDDEN, "Spreminjate lahko samo svoje ocene.");
        }
        return ocena;
    }

    private static Long uporabnikId(Jwt zeton) {
        return Long.valueOf(zeton.getSubject());
    }
}
