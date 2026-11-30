package si.kino.frontendapi.controller.filmi;

import io.swagger.v3.oas.annotations.tags.Tag;
import static org.springframework.http.HttpHeaders.AUTHORIZATION;

import lombok.RequiredArgsConstructor;
import org.springframework.http.HttpStatus;
import org.springframework.security.core.annotation.AuthenticationPrincipal;
import org.springframework.security.oauth2.jwt.Jwt;
import org.springframework.web.bind.annotation.DeleteMapping;
import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.PutMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestHeader;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.ResponseStatus;
import org.springframework.web.bind.annotation.RestController;
import si.kino.frontendapi.client.OceneClient;
import si.kino.frontendapi.client.OceneClient.OcenaStoritve;
import si.kino.frontendapi.dto.filmi.Ocena;
import tools.jackson.databind.JsonNode;

// Lastništvo preverijo Ocene same
@Tag(name = "Ocene")
@RestController
@RequestMapping("/api/ocene")
@RequiredArgsConstructor
public class OcenaController {

    private final OceneClient oceneClient;

    @PostMapping
    @ResponseStatus(HttpStatus.CREATED)
    Ocena ustvari(@RequestBody JsonNode zahteva, @AuthenticationPrincipal Jwt jwt,
                  @RequestHeader(AUTHORIZATION) String auth) {
        OcenaStoritve ocena = oceneClient.ustvari(zahteva, auth);
        return ocena.toOcena(jwt.getSubject());
    }

    @PutMapping("/{id}")
    Ocena posodobi(@PathVariable Long id, @RequestBody JsonNode zahteva, @AuthenticationPrincipal Jwt jwt,
                   @RequestHeader(AUTHORIZATION) String auth) {
        OcenaStoritve ocena = oceneClient.posodobi(id, zahteva, auth);
        return ocena.toOcena(jwt.getSubject());
    }

    @DeleteMapping("/{id}")
    @ResponseStatus(HttpStatus.NO_CONTENT)
    void izbrisi(@PathVariable Long id, @RequestHeader(AUTHORIZATION) String auth) {
        oceneClient.izbrisi(id, auth);
    }
}
