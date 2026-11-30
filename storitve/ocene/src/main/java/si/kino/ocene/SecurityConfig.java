package si.kino.ocene;

import jakarta.servlet.http.HttpServletResponse;
import java.io.IOException;
import java.nio.charset.StandardCharsets;
import javax.crypto.spec.SecretKeySpec;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.security.config.annotation.web.builders.HttpSecurity;
import org.springframework.security.config.http.SessionCreationPolicy;
import org.springframework.security.oauth2.core.DelegatingOAuth2TokenValidator;
import org.springframework.security.oauth2.core.OAuth2AuthenticationException;
import org.springframework.security.oauth2.jose.jws.MacAlgorithm;
import org.springframework.security.oauth2.jwt.*;
import org.springframework.security.web.SecurityFilterChain;

// Žeton izda Uporabniki (HS256, skupni JWT_SECRET), tukaj ga samo preverimo
@Configuration
public class SecurityConfig {

    @Bean
    SecurityFilterChain filter(HttpSecurity http) throws Exception {
        return http
                .csrf(c -> c.disable())
                .sessionManagement(s -> s.sessionCreationPolicy(SessionCreationPolicy.STATELESS))
                .authorizeHttpRequests(a -> a
                        .requestMatchers("/health", "/docs", "/swagger-ui/**", "/v3/api-docs/**").permitAll()
                        .anyRequest().authenticated())
                .oauth2ResourceServer(o -> o
                        .jwt(j -> {})
                        .authenticationEntryPoint((zahteva, odgovor, napaka) -> napaka401(odgovor,
                                napaka instanceof OAuth2AuthenticationException)))
                .build();
    }

    @Bean
    JwtDecoder jwtDecoder(@Value("${JWT_SECRET}") String skrivnost) {
        var kljuc = skrivnost.getBytes(StandardCharsets.UTF_8);
        if (kljuc.length < 32) throw new IllegalStateException("JWT_SECRET mora biti dolg vsaj 32 bajtov.");

        var dekoder = NimbusJwtDecoder.withSecretKey(new SecretKeySpec(kljuc, "HmacSHA256"))
                .macAlgorithm(MacAlgorithm.HS256)
                .build();
        // privzeto preveri exp in nbf, dodamo še, da je sub id uporabnika
        dekoder.setJwtValidator(new DelegatingOAuth2TokenValidator<>(
                JwtValidators.createDefault(),
                new JwtClaimValidator<String>("sub", sub -> sub != null && sub.matches("\\d+"))));
        return dekoder;
    }

    private static void napaka401(HttpServletResponse odgovor, boolean neveljaven) throws IOException {
        odgovor.setStatus(401);
        odgovor.setContentType("application/json;charset=UTF-8");
        odgovor.getWriter().write(neveljaven
                ? "{\"napaka\":\"NEVELJAVEN_ZETON\",\"sporocilo\":\"Neveljaven ali potekel dostopni žeton.\"}"
                : "{\"napaka\":\"NI_ZETONA\",\"sporocilo\":\"Manjka dostopni žeton.\"}");
    }
}
