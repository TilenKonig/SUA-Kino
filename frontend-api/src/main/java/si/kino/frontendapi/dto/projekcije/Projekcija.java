package si.kino.frontendapi.dto.projekcije;

import java.time.Instant;

public record Projekcija(Long id, Long filmId, String filmNaslov, Instant zacetek, Instant konec, Double cena, Dvorana dvorana) {}
