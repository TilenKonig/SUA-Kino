package si.kino.frontendapi.dto.filmi;

import java.util.List;
import si.kino.frontendapi.dto.projekcije.Projekcija;

public record FilmPodrobnosti(Long id, String naslov, String opis, Integer trajanjeMinut, List<String> zanri,
                              Double povprecnaOcena, Long steviloOcen,
                              List<Ocena> ocene,
                              List<Projekcija> projekcije,  // samo prihodnje, urejene po začetku
                              Long seznamOgledovId) {}      // null, če filma ni na mojem seznamu
