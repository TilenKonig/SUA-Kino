package si.kino.frontendapi.controller.vstopnice;

import io.swagger.v3.oas.annotations.tags.Tag;
import static org.springframework.http.HttpHeaders.AUTHORIZATION;

import java.util.List;
import lombok.RequiredArgsConstructor;
import org.springframework.http.HttpStatus;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.PutMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestHeader;
import org.springframework.web.bind.annotation.ResponseStatus;
import org.springframework.web.bind.annotation.RestController;
import si.kino.frontendapi.client.VstopniceClient;
import si.kino.frontendapi.dto.vstopnice.MojaVstopnica;
import si.kino.frontendapi.dto.vstopnice.Vstopnica;
import si.kino.frontendapi.service.VstopnicaService;
import tools.jackson.databind.JsonNode;

// Lastništvo vstopnic preverijo Vstopnice same
@Tag(name = "Vstopnice")
@RestController
@RequiredArgsConstructor
public class VstopnicaController {

    private final VstopnicaService vstopnicaService;
    private final VstopniceClient vstopniceClient;

    @PostMapping("/api/vstopnice")
    @ResponseStatus(HttpStatus.CREATED)
    List<Vstopnica> kupi(@RequestBody JsonNode zahteva, @RequestHeader(AUTHORIZATION) String auth) {
        return vstopniceClient.kupi(zahteva, auth);
    }

    @GetMapping("/api/moje-vstopnice")
    List<MojaVstopnica> mojeVstopnice(@RequestHeader(AUTHORIZATION) String auth) {
        return vstopnicaService.mojeVstopnice(auth);
    }

    @PutMapping("/api/vstopnice/{id}")
    Vstopnica zamenjajSedez(@PathVariable Long id, @RequestBody JsonNode zahteva,
                            @RequestHeader(AUTHORIZATION) String auth) {
        return vstopniceClient.zamenjajSedez(id, zahteva, auth);
    }
}
