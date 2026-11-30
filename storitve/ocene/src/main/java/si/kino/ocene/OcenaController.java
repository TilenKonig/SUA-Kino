package si.kino.ocene;

import org.springframework.web.bind.annotation.*;

@RestController
public class OcenaController {

    @GetMapping("/health")
    String health() {
        return "OK";
    }
}
