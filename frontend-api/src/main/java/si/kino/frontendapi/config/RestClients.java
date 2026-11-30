package si.kino.frontendapi.config;

import java.time.Duration;
import org.springframework.http.client.SimpleClientHttpRequestFactory;
import org.springframework.web.client.RestClient;

public final class RestClients {

    // RestClient za storitev s 5 s timeoutom (sicer bi ob padli storitvi zahteva visela)
    public static RestClient create(String url) {
        var requestFactory = new SimpleClientHttpRequestFactory();
        requestFactory.setConnectTimeout(Duration.ofSeconds(5));
        requestFactory.setReadTimeout(Duration.ofSeconds(5));
        return RestClient.builder().baseUrl(url).requestFactory(requestFactory).build();
    }
}
