package si.kino.frontendapi.logging;

import jakarta.servlet.FilterChain;
import jakarta.servlet.ServletException;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;
import java.io.IOException;
import java.time.Instant;
import java.time.ZoneOffset;
import java.time.format.DateTimeFormatter;
import java.util.UUID;
import lombok.RequiredArgsConstructor;
import org.slf4j.MDC;
import org.springframework.amqp.core.AmqpTemplate;
import org.springframework.core.Ordered;
import org.springframework.core.annotation.Order;
import org.springframework.stereotype.Component;
import org.springframework.web.filter.OncePerRequestFilter;

// Vstopna točka: če odjemalec ne pošlje Correlation-ID, ga ustvari tu. Po odgovoru izpiše log in ga pošlje
// v RabbitMQ (exchange kino.logs). Teče pred Spring Security, da se zabeležita tudi 401 in 403.
@Component
@Order(Ordered.HIGHEST_PRECEDENCE)
@RequiredArgsConstructor
public class LogFilter extends OncePerRequestFilter {

    public static final String GLAVA = "Correlation-ID";
    private static final String APLIKACIJA = "frontend-api";
    private static final String EXCHANGE = "kino.logs";
    private static final DateTimeFormatter CAS = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss,SSS").withZone(ZoneOffset.UTC);

    // Oblika sporočila, ki jo pričakuje storitev logi
    record Log(String timestamp, String logType, String url, String correlationId, String application, String message) {}

    private final AmqpTemplate amqp;

    @Override
    protected void doFilterInternal(HttpServletRequest req, HttpServletResponse res, FilterChain chain)
            throws ServletException, IOException {
        String id = req.getHeader(GLAVA);
        if (id == null || id.isBlank()) id = UUID.randomUUID().toString();
        MDC.put("correlationId", id);
        res.setHeader(GLAVA, id);
        try {
            chain.doFilter(req, res);
        } finally {
            zapisi(req, res.getStatus(), id);
            MDC.clear();
        }
    }

    private void zapisi(HttpServletRequest req, int status, String id) {
        Instant cas = Instant.now();
        String tip = tipLoga(status);
        String url = req.getRequestURL().toString();
        String sporocilo = "Klic storitve %s %s - %d".formatted(req.getMethod(), req.getRequestURI(), status);

        izpisi(cas, tip, url, id, sporocilo);
        posljiVRabbit(new Log(cas.toString(), tip, url, id, APLIKACIJA, sporocilo));
    }

    private static String tipLoga(int status) {
        if (status >= 500) return "ERROR";
        if (status >= 400) return "WARN";
        return "INFO";
    }

    // 2026-12-15 16:26:04,797 INFO <url> Correlation: <id> [frontend-api] - <* sporočilo *>
    private static void izpisi(Instant cas, String tip, String url, String id, String sporocilo) {
        System.out.printf("%s %s %s Correlation: %s [%s] - <* %s *>%n", CAS.format(cas), tip, url, id, APLIKACIJA, sporocilo);
    }

    private void posljiVRabbit(Log log) {
        try {
            amqp.convertAndSend(EXCHANGE, "", log);
        } catch (Exception e) { // RabbitMQ ne sme podreti zahtevka
            System.err.println("Log ni poslan v RabbitMQ: " + e.getMessage());
        }
    }
}
