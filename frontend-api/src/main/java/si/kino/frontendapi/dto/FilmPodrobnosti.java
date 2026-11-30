package si.kino.frontendapi.dto;

import java.util.List;

public record FilmPodrobnosti(Long id, String naslov, String opis, Integer trajanjeMinut, List<String> zanri,
                              Double povprecnaOcena, Long steviloOcen,
                              List<Ocena> ocene,
                              List<Projekcija> projekcije,  // samo prihodnje, urejene po začetku
                              Long seznamOgledovId) {}      // null, če filma ni na mojem seznamu
