package si.kino.frontendapi.dto.uporabniki;

import java.time.Instant;

public record Obvestilo(Long id, String sporocilo, Instant ustvarjeno, boolean prebrano) {}
