package si.kino.frontendapi.dto.vstopnice;

import java.time.Instant;

public record Vstopnica(Long id, Long projekcijaId, Integer vrsta, Integer sedez, Double cena, boolean unovcena, Instant ustvarjeno) {}
