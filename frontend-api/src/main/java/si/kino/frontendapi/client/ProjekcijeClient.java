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

    public List<Projekcija> projekcije(Long filmId, String auth) {
        return rest.get().uri("/projekcije?filmId={id}", filmId).header(AUTHORIZATION, auth)
                .retrieve().body(new ParameterizedTypeReference<>() {});
    }
}
