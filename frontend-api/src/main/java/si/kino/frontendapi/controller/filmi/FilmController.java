package si.kino.frontendapi.controller.filmi;

import static java.util.stream.Collectors.toMap;
import static org.springframework.http.HttpHeaders.AUTHORIZATION;

import java.time.Instant;
import java.util.Comparator;
import java.util.List;
import java.util.Map;
import lombok.RequiredArgsConstructor;
import org.springframework.security.core.annotation.AuthenticationPrincipal;
import org.springframework.security.oauth2.jwt.Jwt;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.RequestHeader;
import org.springframework.web.bind.annotation.RestController;
import si.kino.frontendapi.client.FilmiClient;
import si.kino.frontendapi.client.FilmiClient.Film;
import si.kino.frontendapi.client.OceneClient;
import si.kino.frontendapi.client.OceneClient.Povzetek;
import si.kino.frontendapi.client.ProjekcijeClient;
import si.kino.frontendapi.client.SeznamOgledovClient;
import si.kino.frontendapi.client.SeznamOgledovClient.Vnos;
import si.kino.frontendapi.dto.filmi.FilmKartica;
import si.kino.frontendapi.dto.filmi.FilmPodrobnosti;
import si.kino.frontendapi.dto.projekcije.Projekcija;
import si.kino.frontendapi.dto.filmi.Zanr;

@RestController
@RequiredArgsConstructor
public class FilmController {

    private final FilmiClient filmiClient;
    private final OceneClient oceneClient;
    private final ProjekcijeClient projekcijeClient;
    private final SeznamOgledovClient seznamOgledovClient;

    @GetMapping("/api/filmi")
    List<FilmKartica> filmi(@RequestHeader(AUTHORIZATION) String auth) {
        var filmi = filmiClient.filmi(auth);
        if (filmi.isEmpty()) {
            return List.of();
        }
        var zanri = imenaZanrov(auth);
        // shortcut: Ocene sprejmejo največ 100 filmov, ob več filmih razdeli klic na dele
        var povzetki = oceneClient.povzetki(filmi.stream().map(Film::id).toList(), auth).stream()
                .collect(toMap(Povzetek::filmId, p -> p));
        return filmi.stream().map(f -> {
            var p = povzetki.get(f.id());
            return new FilmKartica(f.id(), f.naslov(), f.trajanjeMinut(), f.zanri(zanri), p.povprecje(), p.stevilo());
        }).toList();
    }

    @GetMapping("/api/filmi/{id}")
    FilmPodrobnosti film(@PathVariable Long id, @AuthenticationPrincipal Jwt jwt, @RequestHeader(AUTHORIZATION) String auth) {
        var film = filmiClient.film(id, auth);
        var povzetek = oceneClient.povzetek(id, auth);
        var ocene = oceneClient.ocene(id, auth).stream().map(o -> o.toOcena(jwt.getSubject())).toList();
        var projekcije = projekcijeClient.projekcije(id, auth).stream()
                .filter(p -> p.zacetek().isAfter(Instant.now()))
                .sorted(Comparator.comparing(Projekcija::zacetek))
                .toList();
        var seznamOgledovId = seznamOgledovClient.seznam(auth).stream()
                .filter(v -> v.filmId().equals(id)).map(Vnos::id).findFirst().orElse(null);
        return new FilmPodrobnosti(film.id(), film.naslov(), film.opis(), film.trajanjeMinut(), film.zanri(imenaZanrov(auth)),
                povzetek.povprecje(), povzetek.stevilo(), ocene, projekcije, seznamOgledovId);
    }

    @GetMapping("/api/zanri")
    List<Zanr> zanri(@RequestHeader(AUTHORIZATION) String auth) {
        return filmiClient.zanri(auth);
    }

    private Map<Long, String> imenaZanrov(String auth) {
        return filmiClient.zanri(auth).stream().collect(toMap(Zanr::id, Zanr::ime));
    }
}
