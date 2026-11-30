package si.kino.frontendapi.service;

import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import lombok.RequiredArgsConstructor;
import org.springframework.stereotype.Service;
import si.kino.frontendapi.client.ProjekcijeClient;
import si.kino.frontendapi.client.VstopniceClient;
import si.kino.frontendapi.dto.projekcije.Projekcija;
import si.kino.frontendapi.dto.projekcije.Sedez;
import si.kino.frontendapi.dto.projekcije.SedeziProjekcije;
import si.kino.frontendapi.dto.vstopnice.MojaVstopnica;
import si.kino.frontendapi.dto.vstopnice.Vstopnica;

// Združuje podatke storitev Projekcije in Vstopnice
@Service
@RequiredArgsConstructor
public class VstopnicaService {

    private final ProjekcijeClient projekcijeClient;
    private final VstopniceClient vstopniceClient;

    public List<Projekcija> projekcije(Long filmId, String auth) {
        if (filmId == null) {
            return projekcijeClient.vseProjekcije(auth);
        }
        return projekcijeClient.projekcije(filmId, auth);
    }

    public SedeziProjekcije sedezi(Long projekcijaId, String auth) {
        Projekcija projekcija = projekcijeClient.projekcija(projekcijaId, auth);
        List<Sedez> zasedeni = vstopniceClient.zasedeniSedezi(projekcijaId, auth);
        return new SedeziProjekcije(projekcija, zasedeni);
    }

    // Vsaki vstopnici doda njeno projekcijo (null, če projekcije ni več)
    public List<MojaVstopnica> mojeVstopnice(String auth) {
        List<Vstopnica> vstopnice = vstopniceClient.mojeVstopnice(auth);
        if (vstopnice.isEmpty()) {
            return List.of();
        }

        Map<Long, Projekcija> projekcije = projekcijePoId(auth);
        List<MojaVstopnica> rezultat = new ArrayList<>();
        for (Vstopnica v : vstopnice) {
            Projekcija projekcija = projekcije.get(v.projekcijaId());
            rezultat.add(new MojaVstopnica(v.id(), v.vrsta(), v.sedez(), v.cena(), v.unovcena(), v.ustvarjeno(), projekcija));
        }
        return rezultat;
    }

    // vse projekcije z enim klicem namesto klica za vsako vstopnico
    private Map<Long, Projekcija> projekcijePoId(String auth) {
        Map<Long, Projekcija> poId = new HashMap<>();
        for (Projekcija p : projekcijeClient.vseProjekcije(auth)) {
            poId.put(p.id(), p);
        }
        return poId;
    }
}
