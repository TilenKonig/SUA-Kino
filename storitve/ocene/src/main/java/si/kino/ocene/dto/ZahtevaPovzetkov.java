package si.kino.ocene.dto;

import jakarta.validation.constraints.NotEmpty;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Size;
import java.util.List;

public record ZahtevaPovzetkov(@NotEmpty @Size(max = 100) List<@NotNull Long> filmIds) {}
