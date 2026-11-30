package si.kino.frontendapi.dto.vstopnice;

import java.time.Instant;
import si.kino.frontendapi.dto.projekcije.Projekcija;

public record MojaVstopnica(Long id, Integer vrsta, Integer sedez, Double cena, boolean unovcena, Instant ustvarjeno,
                            Projekcija projekcija) {}
