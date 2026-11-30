package si.kino.frontendapi.controller.filmi;

import static java.util.stream.Collectors.toMap;
import static org.springframework.http.HttpHeaders.AUTHORIZATION;

import java.util.List;
import lombok.RequiredArgsConstructor;
import org.springframework.http.HttpStatus;
import org.springframework.web.bind.annotation.DeleteMapping;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestHeader;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.ResponseStatus;
import org.springframework.web.bind.annotation.RestController;
import si.kino.frontendapi.client.FilmiClient;
import si.kino.frontendapi.client.FilmiClient.Film;
import si.kino.frontendapi.client.SeznamOgledovClient;
import si.kino.frontendapi.dto.filmi.SeznamOgledovVnos;
import tools.jackson.databind.JsonNode;

@RestController
@RequestMapping("/api/seznam-ogledov")
@RequiredArgsConstructor
public class SeznamOgledovController {

    private final SeznamOgledovClient seznamOgledov;
    private final FilmiClient filmi;

    // naslove filmov dodamo iz storitve Filmi
    @GetMapping
    List<SeznamOgledovVnos> seznam(@RequestHeader(AUTHORIZATION) String auth) {
        var naslovi = filmi.filmi(auth).stream().collect(toMap(Film::id, Film::naslov));
        return seznamOgledov.seznam(auth).stream()
                .map(v -> new SeznamOgledovVnos(v.id(), v.filmId(), naslovi.get(v.filmId())))
                .toList();
    }

    @PostMapping
    @ResponseStatus(HttpStatus.CREATED)
    SeznamOgledovVnos dodaj(@RequestBody JsonNode zahteva, @RequestHeader(AUTHORIZATION) String auth) {
        var vnos = seznamOgledov.dodaj(zahteva, auth);
        return new SeznamOgledovVnos(vnos.id(), vnos.filmId(), filmi.film(vnos.filmId(), auth).naslov());
    }

    @DeleteMapping("/{id}")
    @ResponseStatus(HttpStatus.NO_CONTENT)
    void izbrisi(@PathVariable Long id, @RequestHeader(AUTHORIZATION) String auth) {
        seznamOgledov.izbrisi(id, auth);
    }
}
