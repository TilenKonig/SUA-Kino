package si.kino.frontendapi.exception;

import lombok.extern.slf4j.Slf4j;
import org.springframework.http.HttpStatus;
import org.springframework.http.HttpStatusCode;
import org.springframework.http.MediaType;
import org.springframework.http.ResponseEntity;
import org.springframework.http.converter.HttpMessageNotReadableException;
import org.springframework.web.bind.MethodArgumentNotValidException;
import org.springframework.web.bind.MissingServletRequestParameterException;
import org.springframework.web.bind.annotation.ExceptionHandler;
import org.springframework.web.ErrorResponse;
import org.springframework.web.bind.annotation.RestControllerAdvice;
import org.springframework.web.client.HttpStatusCodeException;
import org.springframework.web.client.ResourceAccessException;
import org.springframework.web.client.RestClientException;
import org.springframework.web.method.annotation.MethodArgumentTypeMismatchException;

@Slf4j
@RestControllerAdvice
public class ErrorHandler {

    // Napako storitve vrnemo nespremenjeno (isti status in telo)
    @ExceptionHandler
    ResponseEntity<String> serviceError(HttpStatusCodeException e) {
        return ResponseEntity.status(e.getStatusCode())
                .contentType(MediaType.APPLICATION_JSON)
                .body(e.getResponseBodyAsString());
    }

    @ExceptionHandler
    ResponseEntity<Napaka> serviceUnavailable(ResourceAccessException e) {
        return error(HttpStatus.SERVICE_UNAVAILABLE, "STORITEV_NEDOSEGLJIVA", "Storitev ni dosegljiva.");
    }

    @ExceptionHandler
    ResponseEntity<Napaka> invalidFields(MethodArgumentNotValidException e) {
        var field = e.getBindingResult().getFieldErrors().getFirst();
        return error(HttpStatus.BAD_REQUEST, "NEVELJAVNI_PODATKI", field.getField() + ": " + field.getDefaultMessage());
    }

    @ExceptionHandler({MissingServletRequestParameterException.class, MethodArgumentTypeMismatchException.class,
            HttpMessageNotReadableException.class})
    ResponseEntity<Napaka> badRequest(Exception e) {
        return error(HttpStatus.BAD_REQUEST, "NEVELJAVNI_PODATKI", "Neveljavna zahteva.");
    }

    // Storitev je odgovorila, a odgovora ne znamo prebrati (pokvarjen JSON, napačna oblika)
    @ExceptionHandler
    ResponseEntity<Napaka> invalidServiceResponse(RestClientException e) {
        log.error("Neveljaven odgovor storitve", e);
        return error(HttpStatus.BAD_GATEWAY, "NEVELJAVEN_ODGOVOR", "Storitev je vrnila neveljaven odgovor.");
    }

    // Vse ostalo; Springove napake (npr. 404 neznana pot, 405 napačna metoda) obdržijo svoj status
    @ExceptionHandler
    ResponseEntity<Napaka> unexpected(Exception e) {
        if (e instanceof ErrorResponse springError) {
            return error(springError.getStatusCode(), "NEVELJAVNA_ZAHTEVA", "Neveljavna zahteva.");
        }
        log.error("Nepričakovana napaka", e);
        return error(HttpStatus.INTERNAL_SERVER_ERROR, "NAPAKA_STREZNIKA", "Prišlo je do napake na strežniku.");
    }

    private static ResponseEntity<Napaka> error(HttpStatusCode status, String code, String message) {
        return ResponseEntity.status(status).body(new Napaka(code, message));
    }
}
