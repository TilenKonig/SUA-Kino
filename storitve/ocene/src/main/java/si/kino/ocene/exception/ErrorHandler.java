package si.kino.ocene.exception;

import org.springframework.dao.DataIntegrityViolationException;
import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.http.converter.HttpMessageNotReadableException;
import org.springframework.web.bind.MethodArgumentNotValidException;
import org.springframework.web.bind.MissingServletRequestParameterException;
import org.springframework.web.bind.annotation.ExceptionHandler;
import org.springframework.web.bind.annotation.RestControllerAdvice;
import org.springframework.web.method.annotation.MethodArgumentTypeMismatchException;
import org.springframework.web.server.ResponseStatusException;
import si.kino.ocene.dto.Napaka;

// Vse napake v dogovorjeni obliki {"napaka": "KODA", "sporocilo": "opis"}
@RestControllerAdvice
public class ErrorHandler {

    @ExceptionHandler
    ResponseEntity<Napaka> status(ResponseStatusException e) {
        var koda = switch (e.getStatusCode().value()) {
            case 404 -> "NI_NAJDENO";
            case 503 -> "STORITEV_NEDOSEGLJIVA";
            default -> "PREPOVEDANO";
        };
        return ResponseEntity.status(e.getStatusCode()).body(new Napaka(koda, e.getReason()));
    }

    @ExceptionHandler
    ResponseEntity<Napaka> neveljavnaPolja(MethodArgumentNotValidException e) {
        var polje = e.getBindingResult().getFieldErrors().getFirst();
        return napaka(HttpStatus.BAD_REQUEST, "NEVELJAVNI_PODATKI", polje.getField() + ": " + polje.getDefaultMessage());
    }

    @ExceptionHandler({MissingServletRequestParameterException.class, MethodArgumentTypeMismatchException.class,
            HttpMessageNotReadableException.class})
    ResponseEntity<Napaka> neveljavnaZahteva(Exception e) {
        return napaka(HttpStatus.BAD_REQUEST, "NEVELJAVNI_PODATKI", "Neveljavna zahteva.");
    }

    @ExceptionHandler
    ResponseEntity<Napaka> zeObstaja(DataIntegrityViolationException e) {
        return napaka(HttpStatus.CONFLICT, "OCENA_ZE_OBSTAJA", "Ta film ste že ocenili.");
    }

    private static ResponseEntity<Napaka> napaka(HttpStatus status, String koda, String sporocilo) {
        return ResponseEntity.status(status).body(new Napaka(koda, sporocilo));
    }
}
