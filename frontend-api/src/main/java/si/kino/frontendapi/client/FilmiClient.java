package si.kino.frontendapi.client;

import static org.springframework.http.HttpHeaders.AUTHORIZATION;

import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.core.ParameterizedTypeReference;
import org.springframework.stereotype.Component;
import org.springframework.web.client.RestClient;
import tools.jackson.databind.JsonNode;
import si.kino.frontendapi.config.RestClients;
import si.kino.frontendapi.dto.filmi.Zanr;

@Component
public class FilmiClient {

    // film, kot ga vrne storitev Filmi (žanri samo kot id-ji)
    public record Film(Long id, String naslov, String opis, Integer trajanjeMinut, List<Long> zanrIds) {

        public List<String> zanri(Map<Long, String> imenaZanrov) {
            List<String> zanri = new ArrayList<>();
            for (Long zanrId : zanrIds) {
                zanri.add(imenaZanrov.get(zanrId));
            }
            return zanri;
        }
    }

    private final RestClient rest;

    public FilmiClient(@Value("${FILMI_URL}") String url) {
        rest = RestClients.create(url);
    }

    public List<Film> filmi(String auth) {
        return rest.get()
                .uri("/filmi")
                .header(AUTHORIZATION, auth)
                .retrieve()
                .body(new ParameterizedTypeReference<>() {});
    }

    public Film film(Long id, String auth) {
        return rest.get()
                .uri("/filmi/{id}", id)
                .header(AUTHORIZATION, auth)
                .retrieve()
                .body(Film.class);
    }

    public List<Zanr> zanri(String auth) {
        return rest.get()
                .uri("/zanri")
                .header(AUTHORIZATION, auth)
                .retrieve()
                .body(new ParameterizedTypeReference<>() {});
    }

    public Film ustvariFilm(JsonNode zahteva, String auth) {
        return rest.post()
                .uri("/filmi")
                .header(AUTHORIZATION, auth)
                .body(zahteva)
                .retrieve()
                .body(Film.class);
    }

    public Film posodobiFilm(Long id, JsonNode zahteva, String auth) {
        return rest.put()
                .uri("/filmi/{id}", id)
                .header(AUTHORIZATION, auth)
                .body(zahteva)
                .retrieve()
                .body(Film.class);
    }

    public void izbrisiFilm(Long id, String auth) {
        rest.delete()
                .uri("/filmi/{id}", id)
                .header(AUTHORIZATION, auth)
                .retrieve()
                .toBodilessEntity();
    }

    public Zanr ustvariZanr(JsonNode zahteva, String auth) {
        return rest.post()
                .uri("/zanri")
                .header(AUTHORIZATION, auth)
                .body(zahteva)
                .retrieve()
                .body(Zanr.class);
    }

    public void izbrisiZanr(Long id, String auth) {
        rest.delete()
                .uri("/zanri/{id}", id)
                .header(AUTHORIZATION, auth)
                .retrieve()
                .toBodilessEntity();
    }
}
