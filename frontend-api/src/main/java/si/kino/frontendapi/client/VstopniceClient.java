package si.kino.frontendapi.client;

import static org.springframework.http.HttpHeaders.AUTHORIZATION;

import java.util.List;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.core.ParameterizedTypeReference;
import org.springframework.stereotype.Component;
import org.springframework.web.client.RestClient;
import si.kino.frontendapi.config.RestClients;
import si.kino.frontendapi.dto.projekcije.Sedez;
import si.kino.frontendapi.dto.vstopnice.Vstopnica;
import tools.jackson.databind.JsonNode;

@Component
public class VstopniceClient {

    // odgovor storitve: {projekcijaId, zasedeni: [{vrsta, sedez}]}
    public record ZasedeniSedezi(List<Sedez> zasedeni) {}

    private final RestClient rest;

    public VstopniceClient(@Value("${VSTOPNICE_URL}") String url) {
        rest = RestClients.create(url);
    }

    public List<Vstopnica> mojeVstopnice(String auth) {
        return rest.get()
                .uri("/vstopnice")
                .header(AUTHORIZATION, auth)
                .retrieve()
                .body(new ParameterizedTypeReference<>() {});
    }

    public List<Sedez> zasedeniSedezi(Long projekcijaId, String auth) {
        ZasedeniSedezi odgovor = rest.get()
                .uri("/vstopnice/projekcija/{id}/zasedeni", projekcijaId)
                .header(AUTHORIZATION, auth)
                .retrieve()
                .body(ZasedeniSedezi.class);
        return odgovor.zasedeni();
    }

    // en ali več sedežev naenkrat
    public List<Vstopnica> kupi(JsonNode zahteva, String auth) {
        return rest.post()
                .uri("/vstopnice/skupinski")
                .header(AUTHORIZATION, auth)
                .body(zahteva)
                .retrieve()
                .body(new ParameterizedTypeReference<>() {});
    }

    public Vstopnica zamenjajSedez(Long id, JsonNode zahteva, String auth) {
        return rest.put()
                .uri("/vstopnice/{id}", id)
                .header(AUTHORIZATION, auth)
                .body(zahteva)
                .retrieve()
                .body(Vstopnica.class);
    }

    public Vstopnica unovci(Long id, String auth) {
        return rest.put()
                .uri("/vstopnice/{id}/unovci", id)
                .header(AUTHORIZATION, auth)
                .retrieve()
                .body(Vstopnica.class);
    }
}
