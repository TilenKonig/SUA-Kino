package si.kino.ocene;

import static org.junit.jupiter.api.Assertions.assertEquals;

import org.junit.jupiter.api.Test;
import org.springframework.amqp.rabbit.connection.CachingConnectionFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;

// Preveri, da se RABBITMQ_URL res prebere (brez tega se Ocene povežejo na localhost)
@SpringBootTest(properties = {
        "JWT_SECRET=" + OceneTest.SKRIVNOST,
        "FILMI_URL=http://filmi:3000",
        "RABBITMQ_URL=amqp://kino:geslo@rabbitmq:5672"})
class RabbitNaslovTest {

    @Autowired
    CachingConnectionFactory povezava;

    @Test
    void naslovIzOkolja() {
        assertEquals("rabbitmq", povezava.getHost());
        assertEquals(5672, povezava.getPort());
        assertEquals("kino", povezava.getUsername());
    }
}
