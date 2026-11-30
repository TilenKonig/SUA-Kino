package si.kino.ocene;

import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.*;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.*;

import com.jayway.jsonpath.JsonPath;
import com.nimbusds.jose.JWSAlgorithm;
import com.nimbusds.jose.JWSHeader;
import com.nimbusds.jose.crypto.MACSigner;
import com.nimbusds.jwt.JWTClaimsSet;
import com.nimbusds.jwt.SignedJWT;
import java.util.Date;
import org.junit.jupiter.api.Test;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.boot.webmvc.test.autoconfigure.AutoConfigureMockMvc;
import org.springframework.http.MediaType;
import org.springframework.test.web.servlet.MockMvc;
import org.springframework.test.web.servlet.request.MockHttpServletRequestBuilder;

// H2 v pomnilniku namesto Postgresa, žetoni podpisani kot v Uporabnikih
@SpringBootTest(properties = "JWT_SECRET=" + OceneTest.SKRIVNOST)
@AutoConfigureMockMvc
class OceneTest {

    static final String SKRIVNOST = "testna-skrivnost-dolga-vsaj-32-bajtov!!";

    @Autowired
    MockMvc mvc;

    static String zeton(String sub, String skrivnost, long sekundeDoPoteka) throws Exception {
        var trditve = new JWTClaimsSet.Builder()
                .subject(sub)
                .claim("vloga", "uporabnik")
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

    @Test
    void zetoni() throws Exception {
        mvc.perform(get("/health")).andExpect(status().isOk());
        mvc.perform(get("/ocene?filmId=1")).andExpect(status().isUnauthorized())
                .andExpect(jsonPath("$.napaka").value("NI_ZETONA"));
        mvc.perform(get("/ocene?filmId=1").header("Authorization", "Bearer " + zeton("1", SKRIVNOST + "x", 3600)))
                .andExpect(status().isUnauthorized()).andExpect(jsonPath("$.napaka").value("NEVELJAVEN_ZETON"));
        mvc.perform(get("/ocene?filmId=1").header("Authorization", "Bearer " + zeton("1", SKRIVNOST, -60)))
                .andExpect(status().isUnauthorized());
        mvc.perform(get("/ocene?filmId=1").header("Authorization", "Bearer " + zeton("abc", SKRIVNOST, 3600)))
                .andExpect(status().isUnauthorized());
    }

    @Test
    void ocene() throws Exception {
        // uporabnikId v telesu se ignorira, vedno velja sub
        var odgovor = mvc.perform(kot("1", post("/ocene"))
                        .content("{\"filmId\": 7, \"ocena\": 4, \"komentar\": \"dober\", \"uporabnikId\": 99}"))
                .andExpect(status().isCreated())
                .andExpect(jsonPath("$.uporabnikId").value(1))
                .andReturn().getResponse().getContentAsString();
        var id = JsonPath.read(odgovor, "$.id").toString();

        mvc.perform(kot("2", post("/ocene")).content("{\"filmId\": 7, \"ocena\": 2}")).andExpect(status().isCreated());
        mvc.perform(kot("1", post("/ocene")).content("{\"filmId\": 7, \"ocena\": 5}"))
                .andExpect(status().isConflict()).andExpect(jsonPath("$.napaka").value("OCENA_ZE_OBSTAJA"));
        mvc.perform(kot("1", post("/ocene")).content("{\"filmId\": 7, \"ocena\": 6}"))
                .andExpect(status().isBadRequest()).andExpect(jsonPath("$.napaka").value("NEVELJAVNI_PODATKI"));

        mvc.perform(kot("1", get("/ocene?filmId=7"))).andExpect(jsonPath("$.length()").value(2));
        mvc.perform(kot("1", get("/ocene/povzetek?filmId=7")))
                .andExpect(jsonPath("$.povprecje").value(3.0)).andExpect(jsonPath("$.stevilo").value(2));
        mvc.perform(kot("1", get("/ocene/povzetek?filmId=8")))
                .andExpect(jsonPath("$.povprecje").value(0.0)).andExpect(jsonPath("$.stevilo").value(0));

        mvc.perform(kot("2", put("/ocene/" + id)).content("{\"ocena\": 1}")).andExpect(status().isForbidden());
        mvc.perform(kot("2", delete("/ocene/" + id))).andExpect(status().isForbidden());
        mvc.perform(kot("1", put("/ocene/" + id)).content("{\"ocena\": 5, \"komentar\": \"odličen\"}"))
                .andExpect(status().isOk()).andExpect(jsonPath("$.ocena").value(5));
        mvc.perform(kot("1", delete("/ocene/" + id))).andExpect(status().isNoContent());
        mvc.perform(kot("1", delete("/ocene/" + id))).andExpect(status().isNotFound())
                .andExpect(jsonPath("$.napaka").value("NI_NAJDENO"));
    }
}
