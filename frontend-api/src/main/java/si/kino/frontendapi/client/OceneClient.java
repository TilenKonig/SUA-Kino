package si.kino.frontendapi.client;

import static org.springframework.http.HttpHeaders.AUTHORIZATION;

import java.time.Instant;
import java.util.List;
import java.util.Map;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.core.ParameterizedTypeReference;
import org.springframework.stereotype.Component;
import org.springframework.web.client.RestClient;
import si.kino.frontendapi.config.RestClients;
import si.kino.frontendapi.dto.filmi.Ocena;
import tools.jackson.databind.JsonNode;

@Component
public class OceneClient {

    // ocena, kot jo vrne storitev Ocene
    public record OcenaStoritve(Long id, Long filmId, Long uporabnikId, Integer ocena, String komentar, Instant ustvarjena) {

        // mojaOcena = ocena prijavljenega uporabnika (sub iz žetona)
        public Ocena toOcena(String sub) {
            boolean mojaOcena = uporabnikId.toString().equals(sub);
            return new Ocena(id, filmId, uporabnikId, ocena, komentar, ustvarjena, mojaOcena);
        }
    }

    public record Povzetek(Long filmId, Double povprecje, Long stevilo) {}

    private final RestClient rest;

    public OceneClient(@Value("${OCENE_URL}") String url) {
        rest = RestClients.create(url);
    }

    public List<OcenaStoritve> ocene(Long filmId, String auth) {
        return rest.get()
                .uri("/ocene?filmId={filmId}", filmId)
                .header(AUTHORIZATION, auth)
                .retrieve()
                .body(new ParameterizedTypeReference<>() {});
    }

    public Povzetek povzetek(Long filmId, String auth) {
        return rest.get()
                .uri("/ocene/povzetek?filmId={filmId}", filmId)
                .header(AUTHORIZATION, auth)
                .retrieve()
                .body(Povzetek.class);
    }

    // Ocene sprejmejo 1–100 filmov naenkrat
    public List<Povzetek> povzetki(List<Long> filmIds, String auth) {
        return rest.post()
                .uri("/ocene/povzetki")
                .header(AUTHORIZATION, auth)
                .body(Map.of("filmIds", filmIds))
                .retrieve()
                .body(new ParameterizedTypeReference<>() {});
    }

    public OcenaStoritve ustvari(JsonNode zahteva, String auth) {
        return rest.post()
                .uri("/ocene")
                .header(AUTHORIZATION, auth)
                .body(zahteva)
                .retrieve()
                .body(OcenaStoritve.class);
    }

    public OcenaStoritve posodobi(Long id, JsonNode zahteva, String auth) {
        return rest.put()
                .uri("/ocene/{id}", id)
                .header(AUTHORIZATION, auth)
                .body(zahteva)
                .retrieve()
                .body(OcenaStoritve.class);
    }

    public void izbrisi(Long id, String auth) {
        rest.delete()
                .uri("/ocene/{id}", id)
                .header(AUTHORIZATION, auth)
                .retrieve()
                .toBodilessEntity();
    }

    public JsonNode nastaviSkrito(Long id, JsonNode zahteva, String auth) {
        return rest.put()
                .uri("/admin/ocene/{id}/skrita", id)
                .header(AUTHORIZATION, auth)
                .body(zahteva)
                .retrieve()
                .body(JsonNode.class);
    }

    public void izbrisiKotAdmin(Long id, String auth) {
        rest.delete()
                .uri("/admin/ocene/{id}", id)
                .header(AUTHORIZATION, auth)
                .retrieve()
                .toBodilessEntity();
    }
}
