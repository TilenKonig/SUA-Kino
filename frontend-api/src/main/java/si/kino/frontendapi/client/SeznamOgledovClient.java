package si.kino.frontendapi.client;

import static org.springframework.http.HttpHeaders.AUTHORIZATION;

import java.util.List;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.core.ParameterizedTypeReference;
import org.springframework.stereotype.Component;
import org.springframework.web.client.RestClient;
import si.kino.frontendapi.config.RestClients;
import tools.jackson.databind.JsonNode;

@Component
public class SeznamOgledovClient {

    // vnos, kot ga vrne storitev Seznam ogledov
    public record Vnos(Long id, Long filmId) {}

    private final RestClient rest;

    public SeznamOgledovClient(@Value("${SEZNAM_OGLEDOV_URL}") String url) {
        rest = RestClients.create(url);
    }

    public List<Vnos> seznam(String auth) {
        return rest.get()
                .uri("/seznam-ogledov")
                .header(AUTHORIZATION, auth)
                .retrieve()
                .body(new ParameterizedTypeReference<>() {});
    }

    public Vnos dodaj(JsonNode zahteva, String auth) {
        return rest.post()
                .uri("/seznam-ogledov")
                .header(AUTHORIZATION, auth)
                .body(zahteva)
                .retrieve()
                .body(Vnos.class);
    }

    public void izbrisi(Long id, String auth) {
        rest.delete()
                .uri("/seznam-ogledov/{id}", id)
                .header(AUTHORIZATION, auth)
                .retrieve()
                .toBodilessEntity();
    }
}
