package si.kino.frontendapi.client;

import static org.springframework.http.HttpHeaders.AUTHORIZATION;

import java.util.List;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.core.ParameterizedTypeReference;
import org.springframework.stereotype.Component;
import org.springframework.web.client.RestClient;
import si.kino.frontendapi.config.RestClients;
import si.kino.frontendapi.dto.projekcije.Projekcija;

@Component
public class ProjekcijeClient {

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
}
