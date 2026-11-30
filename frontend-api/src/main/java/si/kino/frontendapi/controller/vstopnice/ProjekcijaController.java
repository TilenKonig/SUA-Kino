package si.kino.frontendapi.controller.vstopnice;

import io.swagger.v3.oas.annotations.tags.Tag;
import static org.springframework.http.HttpHeaders.AUTHORIZATION;

import java.util.List;
import lombok.RequiredArgsConstructor;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.RequestHeader;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;
import si.kino.frontendapi.dto.projekcije.Projekcija;
import si.kino.frontendapi.dto.projekcije.SedeziProjekcije;
import si.kino.frontendapi.service.VstopnicaService;

@Tag(name = "Projekcije")
@RestController
@RequestMapping("/api/projekcije")
@RequiredArgsConstructor
public class ProjekcijaController {

    private final VstopnicaService vstopnicaService;

    @GetMapping
    List<Projekcija> projekcije(@RequestParam(required = false) Long filmId,
                                @RequestHeader(AUTHORIZATION) String auth) {
        return vstopnicaService.projekcije(filmId, auth);
    }

    @GetMapping("/{id}/sedezi")
    SedeziProjekcije sedezi(@PathVariable Long id, @RequestHeader(AUTHORIZATION) String auth) {
        return vstopnicaService.sedezi(id, auth);
    }
}
