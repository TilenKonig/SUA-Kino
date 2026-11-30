package si.kino.frontendapi.controller.uporabniki;

import io.swagger.v3.oas.annotations.tags.Tag;
import static org.springframework.http.HttpHeaders.AUTHORIZATION;

import java.util.List;
import lombok.RequiredArgsConstructor;
import org.springframework.http.HttpStatus;
import org.springframework.security.core.annotation.AuthenticationPrincipal;
import org.springframework.security.oauth2.jwt.Jwt;
import org.springframework.web.bind.annotation.DeleteMapping;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.PutMapping;
import org.springframework.web.bind.annotation.RequestHeader;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.ResponseStatus;
import org.springframework.web.bind.annotation.RestController;
import si.kino.frontendapi.client.ObvestilaClient;
import si.kino.frontendapi.dto.uporabniki.Obvestilo;

@Tag(name = "Obvestila")
@RestController
@RequestMapping("/api/obvestila")
@RequiredArgsConstructor
public class ObvestiloController {

    private final ObvestilaClient obvestilaClient;

    @GetMapping
    List<Obvestilo> obvestila(@AuthenticationPrincipal Jwt jwt, @RequestHeader(AUTHORIZATION) String auth) {
        return obvestilaClient.obvestila(jwt.getSubject(), auth);
    }

    @PutMapping("/{id}/prebrano")
    Obvestilo oznaciPrebrano(@PathVariable Long id, @RequestHeader(AUTHORIZATION) String auth) {
        return obvestilaClient.oznaciPrebrano(id, auth);
    }

    @DeleteMapping("/{id}")
    @ResponseStatus(HttpStatus.NO_CONTENT)
    void izbrisi(@PathVariable Long id, @RequestHeader(AUTHORIZATION) String auth) {
        obvestilaClient.izbrisi(id, auth);
    }
}
