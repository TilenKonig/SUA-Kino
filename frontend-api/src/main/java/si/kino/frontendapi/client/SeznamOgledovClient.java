package si.kino.frontendapi.client;

import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;
import org.springframework.web.client.RestClient;
import si.kino.frontendapi.config.RestClients;

@Component
public class SeznamOgledovClient {

    private final RestClient rest;

    public SeznamOgledovClient(@Value("${SEZNAM_OGLEDOV_URL}") String url) {
        rest = RestClients.create(url);
    }
}
