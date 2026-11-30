package si.kino.frontendapi.controller.uporabniki;

import io.swagger.v3.oas.annotations.tags.Tag;
import lombok.RequiredArgsConstructor;
import org.springframework.http.HttpStatus;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.ResponseStatus;
import org.springframework.web.bind.annotation.RestController;
import si.kino.frontendapi.client.UporabnikiClient;
import si.kino.frontendapi.dto.uporabniki.Prijava;
import si.kino.frontendapi.dto.uporabniki.Uporabnik;
import tools.jackson.databind.JsonNode;

@Tag(name = "Avtentikacija")
@RestController
@RequestMapping("/api/avtentikacija")
@RequiredArgsConstructor
public class AvtentikacijaController {

    private final UporabnikiClient uporabnikiClient;

    @PostMapping("/registracija")
    @ResponseStatus(HttpStatus.CREATED)
    Uporabnik registracija(@RequestBody JsonNode zahteva) {
        return uporabnikiClient.registracija(zahteva);
    }

    @PostMapping("/prijava")
    Prijava prijava(@RequestBody JsonNode zahteva) {
        return uporabnikiClient.prijava(zahteva);
    }
}
