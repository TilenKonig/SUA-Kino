package si.kino.frontendapi.client;

import static org.springframework.http.HttpHeaders.AUTHORIZATION;

import java.util.List;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.core.ParameterizedTypeReference;
import org.springframework.stereotype.Component;
import org.springframework.web.client.RestClient;
import tools.jackson.databind.JsonNode;
import si.kino.frontendapi.dto.projekcije.Dvorana;
import java.time.Instant;
import si.kino.frontendapi.config.RestClients;
import si.kino.frontendapi.dto.projekcije.Projekcija;

@Component
public class ProjekcijeClient {

    // projekcija, kot jo pričakuje storitev Projekcije (naslov in trajanje filma pošlje klicatelj)
    public record VnosProjekcije(Long filmId, String filmNaslov, Integer trajanjeMinut, Long dvoranaId,
                                 Instant zacetek, Double cena) {}

    private final RestClient rest;

    public ProjekcijeClient(@Value("${PROJEKCIJE_URL}") String url) {
        rest = RestClients.create(url);
    }

    public List<Projekcija> vseProjekcije(String auth) {
        return rest.get()
                .uri("/projekcije")
                .header(AUTHORIZATION, auth)
                .retrieve()
                .body(new ParameterizedTypeReference<>() {});
    }

    public List<Projekcija> projekcije(Long filmId, String auth) {
        return rest.get()
                .uri("/projekcije?filmId={filmId}", filmId)
                .header(AUTHORIZATION, auth)
                .retrieve()
                .body(new ParameterizedTypeReference<>() {});
    }

    public Projekcija projekcija(Long id, String auth) {
        return rest.get()
                .uri("/projekcije/{id}", id)
                .header(AUTHORIZATION, auth)
                .retrieve()
                .body(Projekcija.class);
    }

    public List<Dvorana> dvorane(String auth) {
        return rest.get()
                .uri("/dvorane")
                .header(AUTHORIZATION, auth)
                .retrieve()
                .body(new ParameterizedTypeReference<>() {});
    }

    public Dvorana ustvariDvorano(JsonNode zahteva, String auth) {
        return rest.post()
                .uri("/dvorane")
                .header(AUTHORIZATION, auth)
                .body(zahteva)
                .retrieve()
                .body(Dvorana.class);
    }

    public Dvorana posodobiDvorano(Long id, JsonNode zahteva, String auth) {
        return rest.put()
                .uri("/dvorane/{id}", id)
                .header(AUTHORIZATION, auth)
                .body(zahteva)
                .retrieve()
                .body(Dvorana.class);
    }

    public void izbrisiDvorano(Long id, String auth) {
        rest.delete()
                .uri("/dvorane/{id}", id)
                .header(AUTHORIZATION, auth)
                .retrieve()
                .toBodilessEntity();
    }

    public Projekcija ustvariProjekcijo(VnosProjekcije vnos, String auth) {
        return rest.post()
                .uri("/projekcije")
                .header(AUTHORIZATION, auth)
                .body(vnos)
                .retrieve()
                .body(Projekcija.class);
    }

    public Projekcija posodobiProjekcijo(Long id, VnosProjekcije vnos, String auth) {
        return rest.put()
                .uri("/projekcije/{id}", id)
                .header(AUTHORIZATION, auth)
                .body(vnos)
                .retrieve()
                .body(Projekcija.class);
    }

    public void izbrisiProjekcijo(Long id, String auth) {
        rest.delete()
                .uri("/projekcije/{id}", id)
                .header(AUTHORIZATION, auth)
                .retrieve()
                .toBodilessEntity();
    }
}
