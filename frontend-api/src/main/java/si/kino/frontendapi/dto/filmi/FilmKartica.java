package si.kino.frontendapi.dto.filmi;

import java.util.List;

public record FilmKartica(Long id, String naslov, Integer trajanjeMinut, List<String> zanri,
                          Double povprecnaOcena, Long steviloOcen) {}
