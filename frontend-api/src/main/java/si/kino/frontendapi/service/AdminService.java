package si.kino.frontendapi.service;

import lombok.RequiredArgsConstructor;
import org.springframework.stereotype.Service;
import si.kino.frontendapi.client.FilmiClient;
import si.kino.frontendapi.client.FilmiClient.Film;
import si.kino.frontendapi.client.ProjekcijeClient;
import si.kino.frontendapi.client.ProjekcijeClient.VnosProjekcije;
import si.kino.frontendapi.dto.projekcije.NovaProjekcija;
import si.kino.frontendapi.dto.projekcije.Projekcija;

// Projekcije ne kličejo storitve Filmi, zato naslov in trajanje filma dodamo tukaj
@Service
@RequiredArgsConstructor
public class AdminService {

    private final FilmiClient filmiClient;
    private final ProjekcijeClient projekcijeClient;

    public Projekcija ustvariProjekcijo(NovaProjekcija projekcija, String auth) {
        VnosProjekcije vnos = vnosSFilmom(projekcija, auth);
        return projekcijeClient.ustvariProjekcijo(vnos, auth);
    }

    public Projekcija posodobiProjekcijo(Long id, NovaProjekcija projekcija, String auth) {
        VnosProjekcije vnos = vnosSFilmom(projekcija, auth);
        return projekcijeClient.posodobiProjekcijo(id, vnos, auth);
    }

    private VnosProjekcije vnosSFilmom(NovaProjekcija projekcija, String auth) {
        Film film = filmiClient.film(projekcija.filmId(), auth);
        return new VnosProjekcije(film.id(), film.naslov(), film.trajanjeMinut(), projekcija.dvoranaId(),
                projekcija.zacetek(), projekcija.cena());
    }
}
