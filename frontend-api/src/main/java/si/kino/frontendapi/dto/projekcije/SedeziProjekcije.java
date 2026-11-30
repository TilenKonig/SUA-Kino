package si.kino.frontendapi.dto.projekcije;

import java.util.List;

// vrste in sedeži dvorane so v projekcija.dvorana
public record SedeziProjekcije(Projekcija projekcija, List<Sedez> zasedeni) {}
