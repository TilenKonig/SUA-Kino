package si.kino.frontendapi.controller.filmi;

import io.swagger.v3.oas.annotations.tags.Tag;
import static org.springframework.http.HttpHeaders.AUTHORIZATION;

import java.util.List;
import lombok.RequiredArgsConstructor;
import org.springframework.http.HttpStatus;
import org.springframework.web.bind.annotation.DeleteMapping;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestHeader;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.ResponseStatus;
import org.springframework.web.bind.annotation.RestController;
import si.kino.frontendapi.client.SeznamOgledovClient;
import si.kino.frontendapi.dto.filmi.SeznamOgledovVnos;
import si.kino.frontendapi.service.SeznamOgledovService;
import tools.jackson.databind.JsonNode;

@Tag(name = "Seznam ogledov")
@RestController
@RequestMapping("/api/seznam-ogledov")
@RequiredArgsConstructor
public class SeznamOgledovController {

    private final SeznamOgledovService seznamOgledovService;
    private final SeznamOgledovClient seznamOgledovClient;

    @GetMapping
    List<SeznamOgledovVnos> seznam(@RequestHeader(AUTHORIZATION) String auth) {
        return seznamOgledovService.seznam(auth);
    }

    @PostMapping
    @ResponseStatus(HttpStatus.CREATED)
    SeznamOgledovVnos dodaj(@RequestBody JsonNode zahteva, @RequestHeader(AUTHORIZATION) String auth) {
        return seznamOgledovService.dodaj(zahteva, auth);
    }

    @DeleteMapping("/{id}")
    @ResponseStatus(HttpStatus.NO_CONTENT)
    void izbrisi(@PathVariable Long id, @RequestHeader(AUTHORIZATION) String auth) {
        seznamOgledovClient.izbrisi(id, auth);
    }
}
