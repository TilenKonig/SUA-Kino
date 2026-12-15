package si.kino.ocene.client;

import static org.springframework.http.HttpStatus.SERVICE_UNAVAILABLE;

import java.time.Duration;
import org.slf4j.MDC;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.http.HttpHeaders;
import org.springframework.http.client.SimpleClientHttpRequestFactory;
import org.springframework.stereotype.Component;
import org.springframework.web.client.HttpClientErrorException;
import org.springframework.web.client.RestClient;
import org.springframework.web.client.RestClientException;
import org.springframework.web.server.ResponseStatusException;

// Klic na filmi service
@Component
public class FilmClient {

    private final RestClient restClient;

    public FilmClient(@Value("${FILMI_URL}") String filmiUrl) {
        var requestFactory = new SimpleClientHttpRequestFactory();
        requestFactory.setConnectTimeout(Duration.ofSeconds(3));
        requestFactory.setReadTimeout(Duration.ofSeconds(3));
        this.restClient = RestClient.builder().baseUrl(filmiUrl).requestFactory(requestFactory).build();
    }

    public boolean filmObstaja(Long filmId, String zeton) {
        try {
            restClient.get()
                    .uri("/filmi/{id}", filmId)
                    .header(HttpHeaders.AUTHORIZATION, "Bearer " + zeton)
                    .header("Correlation-ID", MDC.get("correlationId")) // isti ID kot v prejetem zahtevku
                    .retrieve()
                    .toBodilessEntity();
            return true;
        } catch (HttpClientErrorException.NotFound e) {
            return false;
        } catch (RestClientException e) {
            throw new ResponseStatusException(SERVICE_UNAVAILABLE, "Storitev Filmi ni dosegljiva.");
        }
    }
}
