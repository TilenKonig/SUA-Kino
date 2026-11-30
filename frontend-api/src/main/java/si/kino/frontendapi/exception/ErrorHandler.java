package si.kino.frontendapi.exception;

import org.springframework.http.HttpStatus;
import org.springframework.http.MediaType;
import org.springframework.http.ResponseEntity;
import org.springframework.http.converter.HttpMessageNotReadableException;
import org.springframework.web.bind.MethodArgumentNotValidException;
import org.springframework.web.bind.MissingServletRequestParameterException;
import org.springframework.web.bind.annotation.ExceptionHandler;
import org.springframework.web.bind.annotation.RestControllerAdvice;
import org.springframework.web.client.HttpStatusCodeException;
import org.springframework.web.client.ResourceAccessException;
import org.springframework.web.method.annotation.MethodArgumentTypeMismatchException;
import si.kino.frontendapi.dto.Napaka;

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

    private static ResponseEntity<Napaka> error(HttpStatus status, String code, String message) {
        return ResponseEntity.status(status).body(new Napaka(code, message));
    }
}
