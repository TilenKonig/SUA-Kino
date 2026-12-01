package si.kino.frontendapi.dto.projekcije;

import jakarta.validation.constraints.NotNull;
import java.time.Instant;

// naslov in trajanje filma si Projekcije same preberejo od Filmov
public record NovaProjekcija(@NotNull Long filmId, @NotNull Long dvoranaId, @NotNull Instant zacetek, @NotNull Double cena) {}
