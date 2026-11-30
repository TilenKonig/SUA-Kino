package si.kino.ocene;

import static org.springframework.http.HttpStatus.*;

import jakarta.validation.Valid;
import jakarta.validation.constraints.Max;
import jakarta.validation.constraints.Min;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Size;
import java.util.List;
import lombok.RequiredArgsConstructor;
import org.springframework.security.core.annotation.AuthenticationPrincipal;
import org.springframework.security.oauth2.jwt.Jwt;
import org.springframework.web.bind.annotation.*;
import org.springframework.web.server.ResponseStatusException;

@RestController
@RequiredArgsConstructor
public class OcenaController {

    public record NovaOcena(@NotNull Long filmId, @NotNull @Min(1) @Max(5) Integer ocena, @Size(max = 2000) String komentar) {}

    public record SpremembaOcene(@NotNull @Min(1) @Max(5) Integer ocena, @Size(max = 2000) String komentar) {}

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
    OcenaRepository.Povzetek povzetek(@RequestParam Long filmId) {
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

    // sub je preverjen v SecurityConfig, zato je vedno število
    private static Long uporabnikId(Jwt zeton) {
        return Long.valueOf(zeton.getSubject());
    }
}
