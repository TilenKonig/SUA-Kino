package si.kino.ocene.dto;

import jakarta.validation.constraints.Max;
import jakarta.validation.constraints.Min;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Positive;
import jakarta.validation.constraints.Size;

public record NovaOcena(@NotNull @Positive Long filmId, @NotNull @Min(1) @Max(5) Integer ocena, @Size(max = 2000) String komentar) {}
