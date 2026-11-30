package si.kino.frontendapi.client;

import static org.springframework.http.HttpHeaders.AUTHORIZATION;

import java.util.List;
import java.util.Map;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.core.ParameterizedTypeReference;
import org.springframework.stereotype.Component;
import org.springframework.web.client.RestClient;
import tools.jackson.databind.JsonNode;
import si.kino.frontendapi.config.RestClients;
import si.kino.frontendapi.dto.uporabniki.Obvestilo;

@Component
public class ObvestilaClient {

    private final RestClient rest;

    public ObvestilaClient(@Value("${OBVESTILA_URL}") String url) {
        rest = RestClients.create(url);
    }

    // shortcut: vrne samo prvo stran (privzeta velikost Obvestil), ob veliko obvestilih dodaj strani
    public List<Obvestilo> obvestila(String uporabnikId, String auth) {
        return rest.get()
                .uri("/obvestila?uporabnikId={id}", uporabnikId)
                .header(AUTHORIZATION, auth)
                .retrieve()
                .body(new ParameterizedTypeReference<>() {});
    }

    public Obvestilo oznaciPrebrano(Long id, String auth) {
        return rest.put()
                .uri("/obvestila/{id}/prebrano", id)
                .header(AUTHORIZATION, auth)
                .body(Map.of("prebrano", true))
                .retrieve()
                .body(Obvestilo.class);
    }

    public void izbrisi(Long id, String auth) {
        rest.delete()
                .uri("/obvestila/{id}", id)
                .header(AUTHORIZATION, auth)
                .retrieve()
                .toBodilessEntity();
    }

    public List<Obvestilo> posljiSkupinsko(JsonNode zahteva, String auth) {
        return rest.post()
                .uri("/obvestila/skupinsko")
                .header(AUTHORIZATION, auth)
                .body(zahteva)
                .retrieve()
                .body(new ParameterizedTypeReference<>() {});
    }
}
