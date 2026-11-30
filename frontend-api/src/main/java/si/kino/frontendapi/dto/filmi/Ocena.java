package si.kino.frontendapi.dto.filmi;

import java.time.Instant;

// mojaOcena = ocena prijavljenega uporabnika (za gumba Uredi/Izbriši)
public record Ocena(Long id, Long filmId, Long uporabnikId, Integer ocena, String komentar, Instant ustvarjena,
                    boolean mojaOcena) {}
