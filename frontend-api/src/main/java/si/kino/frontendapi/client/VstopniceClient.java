package si.kino.frontendapi.client;

import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;
import org.springframework.web.client.RestClient;
import si.kino.frontendapi.config.RestClients;

@Component
public class VstopniceClient {

    private final RestClient rest;

    public VstopniceClient(@Value("${VSTOPNICE_URL}") String url) {
        rest = RestClients.create(url);
    }
}
