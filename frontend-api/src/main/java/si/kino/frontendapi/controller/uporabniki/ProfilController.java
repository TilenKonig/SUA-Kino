package si.kino.frontendapi.controller.uporabniki;

import io.swagger.v3.oas.annotations.tags.Tag;
import static org.springframework.http.HttpHeaders.AUTHORIZATION;

import lombok.RequiredArgsConstructor;
import org.springframework.http.HttpStatus;
import org.springframework.security.core.annotation.AuthenticationPrincipal;
import org.springframework.security.oauth2.jwt.Jwt;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PutMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestHeader;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.ResponseStatus;
import org.springframework.web.bind.annotation.RestController;
import si.kino.frontendapi.client.UporabnikiClient;
import si.kino.frontendapi.dto.uporabniki.Uporabnik;
import tools.jackson.databind.JsonNode;

@Tag(name = "Profil")
@RestController
@RequestMapping("/api/profil")
@RequiredArgsConstructor
public class ProfilController {

    private final UporabnikiClient uporabnikiClient;

    @GetMapping
    Uporabnik profil(@AuthenticationPrincipal Jwt jwt, @RequestHeader(AUTHORIZATION) String auth) {
        return uporabnikiClient.uporabnik(jwt.getSubject(), auth);
    }

    @PutMapping
    Uporabnik posodobi(@AuthenticationPrincipal Jwt jwt, @RequestHeader(AUTHORIZATION) String auth,
                       @RequestBody JsonNode zahteva) {
        return uporabnikiClient.posodobi(jwt.getSubject(), zahteva, auth);
    }

    @PutMapping("/geslo")
    @ResponseStatus(HttpStatus.NO_CONTENT)
    void spremeniGeslo(@AuthenticationPrincipal Jwt jwt, @RequestHeader(AUTHORIZATION) String auth,
                       @RequestBody JsonNode zahteva) {
        uporabnikiClient.spremeniGeslo(jwt.getSubject(), zahteva, auth);
    }
}
