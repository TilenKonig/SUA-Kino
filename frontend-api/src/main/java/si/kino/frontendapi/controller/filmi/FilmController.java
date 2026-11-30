package si.kino.frontendapi.controller.filmi;

import io.swagger.v3.oas.annotations.tags.Tag;
import static org.springframework.http.HttpHeaders.AUTHORIZATION;

import java.util.List;
import lombok.RequiredArgsConstructor;
import org.springframework.security.core.annotation.AuthenticationPrincipal;
import org.springframework.security.oauth2.jwt.Jwt;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.RequestHeader;
import org.springframework.web.bind.annotation.RestController;
import si.kino.frontendapi.client.FilmiClient;
import si.kino.frontendapi.dto.filmi.FilmKartica;
import si.kino.frontendapi.dto.filmi.FilmPodrobnosti;
import si.kino.frontendapi.dto.filmi.Zanr;
import si.kino.frontendapi.service.FilmService;

@Tag(name = "Filmi")
@RestController
@RequiredArgsConstructor
public class FilmController {

    private final FilmService filmService;
    private final FilmiClient filmiClient;

    @GetMapping("/api/filmi")
    List<FilmKartica> filmi(@RequestHeader(AUTHORIZATION) String auth) {
        return filmService.filmi(auth);
    }

    @GetMapping("/api/filmi/{id}")
    FilmPodrobnosti film(@PathVariable Long id, @AuthenticationPrincipal Jwt jwt,
                         @RequestHeader(AUTHORIZATION) String auth) {
        return filmService.film(id, jwt.getSubject(), auth);
    }

    @GetMapping("/api/zanri")
    List<Zanr> zanri(@RequestHeader(AUTHORIZATION) String auth) {
        return filmiClient.zanri(auth);
    }
}
