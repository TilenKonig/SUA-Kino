package si.kino.frontendapi.service;

import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import lombok.RequiredArgsConstructor;
import org.springframework.stereotype.Service;
import si.kino.frontendapi.client.FilmiClient;
import si.kino.frontendapi.client.FilmiClient.Film;
import si.kino.frontendapi.client.SeznamOgledovClient;
import si.kino.frontendapi.client.SeznamOgledovClient.Vnos;
import si.kino.frontendapi.dto.filmi.SeznamOgledovVnos;
import tools.jackson.databind.JsonNode;

// Seznam ogledov hrani samo filmId, naslove filmov dodamo iz storitve Filmi
@Service
@RequiredArgsConstructor
public class SeznamOgledovService {

    private final SeznamOgledovClient seznamOgledovClient;
    private final FilmiClient filmiClient;

    public List<SeznamOgledovVnos> seznam(String auth) {
        Map<Long, String> naslovi = nasloviFilmov(auth);

        List<SeznamOgledovVnos> seznam = new ArrayList<>();
        for (Vnos vnos : seznamOgledovClient.seznam(auth)) {
            seznam.add(new SeznamOgledovVnos(vnos.id(), vnos.filmId(), naslovi.get(vnos.filmId())));
        }
        return seznam;
    }

    public SeznamOgledovVnos dodaj(JsonNode zahteva, String auth) {
        Vnos vnos = seznamOgledovClient.dodaj(zahteva, auth);
        Film film = filmiClient.film(vnos.filmId(), auth);
        return new SeznamOgledovVnos(vnos.id(), vnos.filmId(), film.naslov());
    }

    private Map<Long, String> nasloviFilmov(String auth) {
        Map<Long, String> naslovi = new HashMap<>();
        for (Film film : filmiClient.filmi(auth)) {
            naslovi.put(film.id(), film.naslov());
        }
        return naslovi;
    }
}
