package si.kino.frontendapi.client;

import static org.springframework.http.HttpHeaders.AUTHORIZATION;

import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;
import org.springframework.web.client.RestClient;
import java.util.List;
import org.springframework.core.ParameterizedTypeReference;
import si.kino.frontendapi.config.RestClients;
import si.kino.frontendapi.dto.uporabniki.Prijava;
import si.kino.frontendapi.dto.uporabniki.Uporabnik;
import tools.jackson.databind.JsonNode;

@Component
public class UporabnikiClient {

    private final RestClient rest;

    public UporabnikiClient(@Value("${UPORABNIKI_URL}") String url) {
        rest = RestClients.create(url);
    }

    public Uporabnik registracija(JsonNode zahteva) {
        return rest.post()
                .uri("/uporabniki/registracija")
                .body(zahteva)
                .retrieve()
                .body(Uporabnik.class);
    }

    public Prijava prijava(JsonNode zahteva) {
        return rest.post()
                .uri("/uporabniki/prijava")
                .body(zahteva)
                .retrieve()
                .body(Prijava.class);
    }

    public Uporabnik uporabnik(String id, String auth) {
        return rest.get()
                .uri("/uporabniki/{id}", id)
                .header(AUTHORIZATION, auth)
                .retrieve()
                .body(Uporabnik.class);
    }

    public Uporabnik posodobi(String id, JsonNode zahteva, String auth) {
        return rest.put()
                .uri("/uporabniki/{id}", id)
                .header(AUTHORIZATION, auth)
                .body(zahteva)
                .retrieve()
                .body(Uporabnik.class);
    }

    public void spremeniGeslo(String id, JsonNode zahteva, String auth) {
        rest.put()
                .uri("/uporabniki/{id}/geslo", id)
                .header(AUTHORIZATION, auth)
                .body(zahteva)
                .retrieve()
                .toBodilessEntity();
    }

    // shortcut: vrne samo prvo stran (privzeta velikost Uporabnikov), ob veliko uporabnikih dodaj strani
    public List<Uporabnik> vsiUporabniki(String auth) {
        return rest.get()
                .uri("/uporabniki")
                .header(AUTHORIZATION, auth)
                .retrieve()
                .body(new ParameterizedTypeReference<>() {});
    }
}
