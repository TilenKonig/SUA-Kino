package si.kino.ocene;

import static org.mockito.ArgumentMatchers.any;
import static org.mockito.ArgumentMatchers.argThat;
import static org.mockito.ArgumentMatchers.eq;
import static org.mockito.Mockito.verify;
import static org.mockito.Mockito.when;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.*;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.*;

import com.jayway.jsonpath.JsonPath;
import com.nimbusds.jose.JWSAlgorithm;
import com.nimbusds.jose.JWSHeader;
import com.nimbusds.jose.crypto.MACSigner;
import com.nimbusds.jwt.JWTClaimsSet;
import com.nimbusds.jwt.SignedJWT;
import java.util.Date;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.springframework.amqp.rabbit.core.RabbitTemplate;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.boot.webmvc.test.autoconfigure.AutoConfigureMockMvc;
import org.springframework.http.HttpStatus;
import org.springframework.http.MediaType;
import org.springframework.test.web.servlet.MockMvc;
import org.springframework.test.context.bean.override.mockito.MockitoBean;
import org.springframework.test.context.bean.override.mockito.MockitoSpyBean;
import org.springframework.test.web.servlet.request.MockHttpServletRequestBuilder;
import org.springframework.web.server.ResponseStatusException;
import si.kino.ocene.client.FilmClient;
import si.kino.ocene.repository.OcenaRepository;

// H2 v pomnilniku namesto Postgresa, žetoni podpisani kot v Uporabnikih
// RABBITMQ_URL kaže na neobstoječa vrata, da testi ne polnijo pravega queue-ja v Dockerju
@SpringBootTest(properties = {"JWT_SECRET=" + OceneTest.SKRIVNOST, "RABBITMQ_URL=amqp://kino:kino@localhost:1"})
@AutoConfigureMockMvc
class OceneTest {

    static final String SKRIVNOST = "testna-skrivnost-dolga-vsaj-32-bajtov!!";

    @Autowired
    MockMvc mvc;

    @Autowired
    OcenaRepository repozitorij;

    // namesto pravega klica na storitev Filmi
    @MockitoBean
    FilmClient filmClient;

    // pravi bean (če ga ni, test pade), pošiljanje v RabbitMQ pa se pri izpadu le izpiše
    @MockitoSpyBean
    RabbitTemplate amqp;

    @Test
    void correlationIdSeOhraniInLogGreVRabbit() throws Exception {
        mvc.perform(get("/health").header("Correlation-ID", "abc-123"))
                .andExpect(header().string("Correlation-ID", "abc-123"));
        verify(amqp).convertAndSend(eq("kino.logs"), eq(""), argThat((Object log) -> log.toString().contains("abc-123")));
    }

    @Test
    void correlationIdSeUstvariCeGaNi() throws Exception {
        mvc.perform(get("/health")).andExpect(header().exists("Correlation-ID"));
    }

    @BeforeEach
    void pripravi() {
        repozitorij.deleteAll();
        when(filmClient.filmObstaja(any(), any())).thenReturn(true);
    }

    // --- pomožne metode ---

    static String zeton(String sub, String skrivnost, long sekundeDoPoteka) throws Exception {
        return zeton(sub, "uporabnik", skrivnost, sekundeDoPoteka);
    }

    static String zeton(String sub, String vloga, String skrivnost, long sekundeDoPoteka) throws Exception {
        var trditve = new JWTClaimsSet.Builder()
                .subject(sub)
                .claim("vloga", vloga)
                .expirationTime(new Date(System.currentTimeMillis() + sekundeDoPoteka * 1000))
                .build();
        var jwt = new SignedJWT(new JWSHeader(JWSAlgorithm.HS256), trditve);
        jwt.sign(new MACSigner(skrivnost));
        return jwt.serialize();
    }

    static MockHttpServletRequestBuilder kot(String sub, MockHttpServletRequestBuilder zahteva) throws Exception {
        return zahteva.header("Authorization", "Bearer " + zeton(sub, SKRIVNOST, 3600))
                .contentType(MediaType.APPLICATION_JSON);
    }

    static MockHttpServletRequestBuilder kotAdmin(MockHttpServletRequestBuilder zahteva) throws Exception {
        return zahteva.header("Authorization", "Bearer " + zeton("100", "admin", SKRIVNOST, 3600))
                .contentType(MediaType.APPLICATION_JSON);
    }

    String ustvariOceno(String sub, long filmId, int ocena) throws Exception {
        var odgovor = mvc.perform(kot(sub, post("/ocene")).content("{\"filmId\": %d, \"ocena\": %d}".formatted(filmId, ocena)))
                .andExpect(status().isCreated())
                .andReturn().getResponse().getContentAsString();
        return JsonPath.read(odgovor, "$.id").toString();
    }

    // --- žetoni ---

    @Test
    void healthBrezZetona200() throws Exception {
        mvc.perform(get("/health")).andExpect(status().isOk());
    }

    @Test
    void brezZetona401() throws Exception {
        mvc.perform(get("/ocene?filmId=1"))
                .andExpect(status().isUnauthorized())
                .andExpect(jsonPath("$.napaka").value("NI_ZETONA"));
    }

    @Test
    void ponarejenZeton401() throws Exception {
        mvc.perform(get("/ocene?filmId=1").header("Authorization", "Bearer " + zeton("1", SKRIVNOST + "x", 3600)))
                .andExpect(status().isUnauthorized())
                .andExpect(jsonPath("$.napaka").value("NEVELJAVEN_ZETON"));
    }

    @Test
    void potekelZeton401() throws Exception {
        mvc.perform(get("/ocene?filmId=1").header("Authorization", "Bearer " + zeton("1", SKRIVNOST, -60)))
                .andExpect(status().isUnauthorized());
    }

    @Test
    void subNiStevilka401() throws Exception {
        mvc.perform(get("/ocene?filmId=1").header("Authorization", "Bearer " + zeton("abc", SKRIVNOST, 3600)))
                .andExpect(status().isUnauthorized());
    }

    // --- ustvarjanje ---

    @Test
    void ustvariOceno201InUporabnikIzZetona() throws Exception {
        mvc.perform(kot("1", post("/ocene"))
                        .content("{\"filmId\": 7, \"ocena\": 4, \"komentar\": \"dober\", \"uporabnikId\": 99}"))
                .andExpect(status().isCreated())
                .andExpect(jsonPath("$.uporabnikId").value(1))
                .andExpect(jsonPath("$.komentar").value("dober"));
    }

    @Test
    void filmNeObstaja404() throws Exception {
        when(filmClient.filmObstaja(eq(999L), any())).thenReturn(false);
        mvc.perform(kot("1", post("/ocene")).content("{\"filmId\": 999, \"ocena\": 4}"))
                .andExpect(status().isNotFound())
                .andExpect(jsonPath("$.napaka").value("NI_NAJDENO"));
    }

    @Test
    void filmiNedosegljivi503() throws Exception {
        when(filmClient.filmObstaja(any(), any()))
                .thenThrow(new ResponseStatusException(HttpStatus.SERVICE_UNAVAILABLE, "Storitev Filmi ni dosegljiva."));
        mvc.perform(kot("1", post("/ocene")).content("{\"filmId\": 7, \"ocena\": 4}"))
                .andExpect(status().isServiceUnavailable())
                .andExpect(jsonPath("$.napaka").value("STORITEV_NEDOSEGLJIVA"));
    }

    @Test
    void filmIdNiPozitiven400() throws Exception {
        mvc.perform(kot("1", post("/ocene")).content("{\"filmId\": 0, \"ocena\": 4}"))
                .andExpect(status().isBadRequest());
    }

    @Test
    void dvojnaOcena409() throws Exception {
        ustvariOceno("1", 7, 4);
        mvc.perform(kot("1", post("/ocene")).content("{\"filmId\": 7, \"ocena\": 5}"))
                .andExpect(status().isConflict())
                .andExpect(jsonPath("$.napaka").value("OCENA_ZE_OBSTAJA"));
    }

    @Test
    void ocenaIzvenObmocja400() throws Exception {
        mvc.perform(kot("1", post("/ocene")).content("{\"filmId\": 7, \"ocena\": 6}"))
                .andExpect(status().isBadRequest())
                .andExpect(jsonPath("$.napaka").value("NEVELJAVNI_PODATKI"));
    }

    // --- branje ---

    @Test
    void oceneFilma() throws Exception {
        ustvariOceno("1", 7, 4);
        ustvariOceno("2", 7, 2);
        ustvariOceno("1", 8, 5);
        mvc.perform(kot("1", get("/ocene?filmId=7"))).andExpect(jsonPath("$.length()").value(2));
    }

    @Test
    void povzetek() throws Exception {
        ustvariOceno("1", 7, 4);
        ustvariOceno("2", 7, 2);
        mvc.perform(kot("1", get("/ocene/povzetek?filmId=7")))
                .andExpect(jsonPath("$.povprecje").value(3.0))
                .andExpect(jsonPath("$.stevilo").value(2));
    }

    @Test
    void povzetekBrezOcen() throws Exception {
        mvc.perform(kot("1", get("/ocene/povzetek?filmId=8")))
                .andExpect(jsonPath("$.povprecje").value(0.0))
                .andExpect(jsonPath("$.stevilo").value(0));
    }

    // --- spreminjanje in brisanje ---

    @Test
    void spremeniSvojoOceno200() throws Exception {
        var id = ustvariOceno("1", 7, 4);
        mvc.perform(kot("1", put("/ocene/" + id)).content("{\"ocena\": 5, \"komentar\": \"odličen\"}"))
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.ocena").value(5))
                .andExpect(jsonPath("$.komentar").value("odličen"));
    }

    @Test
    void spremeniTujoOceno403() throws Exception {
        var id = ustvariOceno("1", 7, 4);
        mvc.perform(kot("2", put("/ocene/" + id)).content("{\"ocena\": 1}"))
                .andExpect(status().isForbidden());
    }

    @Test
    void izbrisiSvojoOceno204() throws Exception {
        var id = ustvariOceno("1", 7, 4);
        mvc.perform(kot("1", delete("/ocene/" + id))).andExpect(status().isNoContent());
    }

    @Test
    void izbrisiTujoOceno403() throws Exception {
        var id = ustvariOceno("1", 7, 4);
        mvc.perform(kot("2", delete("/ocene/" + id))).andExpect(status().isForbidden());
    }

    @Test
    void izbrisiNeobstojeco404() throws Exception {
        mvc.perform(kot("1", delete("/ocene/999")))
                .andExpect(status().isNotFound())
                .andExpect(jsonPath("$.napaka").value("NI_NAJDENO"));
    }

    // --- povzetki za več filmov ---

    @Test
    void povzetkiVecFilmov() throws Exception {
        ustvariOceno("1", 7, 4);
        ustvariOceno("2", 7, 2);
        ustvariOceno("1", 8, 5);
        mvc.perform(kot("1", post("/ocene/povzetki")).content("{\"filmIds\": [7, 8, 9]}"))
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.length()").value(3))
                .andExpect(jsonPath("$[0].filmId").value(7))
                .andExpect(jsonPath("$[0].povprecje").value(3.0))
                .andExpect(jsonPath("$[1].stevilo").value(1))
                .andExpect(jsonPath("$[2].filmId").value(9))
                .andExpect(jsonPath("$[2].stevilo").value(0));
    }

    @Test
    void povzetkiPrazenSeznam400() throws Exception {
        mvc.perform(kot("1", post("/ocene/povzetki")).content("{\"filmIds\": []}"))
                .andExpect(status().isBadRequest());
    }

    // --- admin ---

    @Test
    void adminSkrijeOceno() throws Exception {
        var id = ustvariOceno("1", 7, 4);
        ustvariOceno("2", 7, 2);
        mvc.perform(kotAdmin(put("/admin/ocene/" + id + "/skrita")).content("{\"skrita\": true}"))
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.skrita").value(true));

        // skrita ocena se ne vidi in ne šteje v povzetek
        mvc.perform(kot("1", get("/ocene?filmId=7"))).andExpect(jsonPath("$.length()").value(1));
        mvc.perform(kot("1", get("/ocene/povzetek?filmId=7")))
                .andExpect(jsonPath("$.povprecje").value(2.0))
                .andExpect(jsonPath("$.stevilo").value(1));
    }

    @Test
    void adminPokazeOceno() throws Exception {
        var id = ustvariOceno("1", 7, 4);
        mvc.perform(kotAdmin(put("/admin/ocene/" + id + "/skrita")).content("{\"skrita\": true}"));
        mvc.perform(kotAdmin(put("/admin/ocene/" + id + "/skrita")).content("{\"skrita\": false}"))
                .andExpect(status().isOk());
        mvc.perform(kot("1", get("/ocene?filmId=7"))).andExpect(jsonPath("$.length()").value(1));
    }

    @Test
    void uporabnikNeMoreSkriti403() throws Exception {
        var id = ustvariOceno("1", 7, 4);
        mvc.perform(kot("1", put("/admin/ocene/" + id + "/skrita")).content("{\"skrita\": true}"))
                .andExpect(status().isForbidden())
                .andExpect(jsonPath("$.napaka").value("PREPOVEDANO"));
    }

    @Test
    void adminIzbriseTujoOceno204() throws Exception {
        var id = ustvariOceno("1", 7, 4);
        mvc.perform(kotAdmin(delete("/admin/ocene/" + id))).andExpect(status().isNoContent());
        mvc.perform(kot("1", get("/ocene?filmId=7"))).andExpect(jsonPath("$.length()").value(0));
    }

    @Test
    void uporabnikNeMoreBrisatiKotAdmin403() throws Exception {
        var id = ustvariOceno("1", 7, 4);
        mvc.perform(kot("1", delete("/admin/ocene/" + id)))
                .andExpect(status().isForbidden())
                .andExpect(jsonPath("$.napaka").value("PREPOVEDANO"));
    }

    @Test
    void adminIzbriseNeobstojeco404() throws Exception {
        mvc.perform(kotAdmin(delete("/admin/ocene/999"))).andExpect(status().isNotFound());
    }
}
