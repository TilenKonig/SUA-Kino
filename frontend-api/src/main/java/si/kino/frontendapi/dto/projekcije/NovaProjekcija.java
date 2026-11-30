package si.kino.frontendapi.dto.projekcije;

import jakarta.validation.constraints.NotNull;
import java.time.Instant;

// Admin pošlje samo filmId, naslov in trajanje filma doda Frontend API
public record NovaProjekcija(@NotNull Long filmId, @NotNull Long dvoranaId, @NotNull Instant zacetek, @NotNull Double cena) {}
