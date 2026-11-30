package si.kino.frontendapi.client;

import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;
import org.springframework.web.client.RestClient;
import si.kino.frontendapi.config.RestClients;

@Component
public class UporabnikiClient {

    private final RestClient rest;

    public UporabnikiClient(@Value("${UPORABNIKI_URL}") String url) {
        rest = RestClients.create(url);
    }
}
