package si.kino.ocene.logging;

import jakarta.servlet.FilterChain;
import jakarta.servlet.ServletException;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;
import java.io.IOException;
import java.time.Instant;
import java.util.UUID;
import lombok.RequiredArgsConstructor;
import org.slf4j.MDC;
import org.springframework.amqp.core.AmqpTemplate;
import org.springframework.core.Ordered;
import org.springframework.core.annotation.Order;
import org.springframework.stereotype.Component;
import org.springframework.web.filter.OncePerRequestFilter;

// Za vsak zahtevek: prevzame/ustvari Correlation-ID, po odgovoru izpiše log in ga pošlje v RabbitMQ (exchange kino.logs).
// Teče pred Spring Security, da se zabeležita tudi 401 in 403.
@Component
@Order(Ordered.HIGHEST_PRECEDENCE)
@RequiredArgsConstructor
public class LogFilter extends OncePerRequestFilter {

    public static final String GLAVA = "Correlation-ID";
    private static final String EXCHANGE = "kino.logs";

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
        String tip = status >= 500 ? "ERROR" : status >= 400 ? "WARN" : "INFO";
        var log = new Log(Instant.now().toString(), tip, req.getRequestURL().toString(), id, "ocene",
                "Klic storitve %s %s - %d".formatted(req.getMethod(), req.getRequestURI(), status));
        System.out.println("%s %s %s Correlation: %s [ocene] - <* %s *>".formatted(
                log.timestamp().substring(0, 23).replace('T', ' ').replace('.', ','), tip, log.url(), id, log.message()));
        try {
            amqp.convertAndSend(EXCHANGE, "", log);
        } catch (Exception e) { // RabbitMQ ne sme podreti zahtevka
            System.err.println("Log ni poslan v RabbitMQ: " + e.getMessage());
        }
    }
}
