package si.kino.frontendapi.service;

import java.time.Instant;
import java.util.ArrayList;
import java.util.Comparator;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import lombok.RequiredArgsConstructor;
import org.springframework.stereotype.Service;
import si.kino.frontendapi.client.FilmiClient;
import si.kino.frontendapi.client.FilmiClient.Film;
import si.kino.frontendapi.client.OceneClient;
import si.kino.frontendapi.client.OceneClient.OcenaStoritve;
import si.kino.frontendapi.client.OceneClient.Povzetek;
import si.kino.frontendapi.client.ProjekcijeClient;
import si.kino.frontendapi.client.SeznamOgledovClient;
import si.kino.frontendapi.client.SeznamOgledovClient.Vnos;
import si.kino.frontendapi.dto.filmi.FilmKartica;
import si.kino.frontendapi.dto.filmi.FilmPodrobnosti;
import si.kino.frontendapi.dto.filmi.Ocena;
import si.kino.frontendapi.dto.filmi.Zanr;
import si.kino.frontendapi.dto.projekcije.Projekcija;

// Združuje podatke storitev Filmi, Ocene, Projekcije in Seznam ogledov
@Service
@RequiredArgsConstructor
public class FilmService {

    private final FilmiClient filmiClient;
    private final OceneClient oceneClient;
    private final ProjekcijeClient projekcijeClient;
    private final SeznamOgledovClient seznamOgledovClient;

    // Seznam filmov z imeni žanrov in povprečno oceno
    public List<FilmKartica> filmi(String auth) {
        List<Film> filmi = filmiClient.filmi(auth);
        if (filmi.isEmpty()) {
            return List.of();
        }

        Map<Long, String> imenaZanrov = imenaZanrov(auth);
        Map<Long, Povzetek> povzetki = povzetkiPoFilmih(filmi, auth);

        List<FilmKartica> kartice = new ArrayList<>();
        for (Film film : filmi) {
            Povzetek povzetek = povzetki.get(film.id());
            kartice.add(new FilmKartica(film.id(), film.naslov(), film.trajanjeMinut(), film.zanri(imenaZanrov),
                    povzetek.povprecje(), povzetek.stevilo()));
        }
        return kartice;
    }

    // Vse za stran filma: podatki, ocene, prihodnje projekcije in ali je film na mojem seznamu
    public FilmPodrobnosti film(Long id, String uporabnikId, String auth) {
        Film film = filmiClient.film(id, auth);
        Povzetek povzetek = oceneClient.povzetek(id, auth);
        List<Ocena> ocene = ocene(id, uporabnikId, auth);
        List<Projekcija> projekcije = prihodnjeProjekcije(id, auth);
        Long seznamOgledovId = seznamOgledovId(id, auth);

        return new FilmPodrobnosti(film.id(), film.naslov(), film.opis(), film.trajanjeMinut(), film.zanri(imenaZanrov(auth)),
                povzetek.povprecje(), povzetek.stevilo(), ocene, projekcije, seznamOgledovId);
    }

    private Map<Long, String> imenaZanrov(String auth) {
        Map<Long, String> imena = new HashMap<>();
        for (Zanr zanr : filmiClient.zanri(auth)) {
            imena.put(zanr.id(), zanr.ime());
        }
        return imena;
    }

    // shortcut: Ocene sprejmejo največ 100 filmov, ob več filmih razdeli klic na dele
    private Map<Long, Povzetek> povzetkiPoFilmih(List<Film> filmi, String auth) {
        List<Long> filmIds = new ArrayList<>();
        for (Film film : filmi) {
            filmIds.add(film.id());
        }

        Map<Long, Povzetek> povzetki = new HashMap<>();
        for (Povzetek povzetek : oceneClient.povzetki(filmIds, auth)) {
            povzetki.put(povzetek.filmId(), povzetek);
        }
        return povzetki;
    }

    private List<Ocena> ocene(Long filmId, String uporabnikId, String auth) {
        List<Ocena> ocene = new ArrayList<>();
        for (OcenaStoritve ocena : oceneClient.ocene(filmId, auth)) {
            ocene.add(ocena.toOcena(uporabnikId));
        }
        return ocene;
    }

    private List<Projekcija> prihodnjeProjekcije(Long filmId, String auth) {
        Instant zdaj = Instant.now();
        List<Projekcija> prihodnje = new ArrayList<>();
        for (Projekcija projekcija : projekcijeClient.projekcije(filmId, auth)) {
            if (projekcija.zacetek().isAfter(zdaj)) {
                prihodnje.add(projekcija);
            }
        }
        prihodnje.sort(Comparator.comparing(Projekcija::zacetek));
        return prihodnje;
    }

    // id vnosa na mojem seznamu ogledov ali null, če filma ni na seznamu
    private Long seznamOgledovId(Long filmId, String auth) {
        for (Vnos vnos : seznamOgledovClient.seznam(auth)) {
            if (vnos.filmId().equals(filmId)) {
                return vnos.id();
            }
        }
        return null;
    }
}
