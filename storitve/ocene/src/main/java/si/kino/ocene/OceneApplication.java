package si.kino.ocene;

import io.swagger.v3.oas.annotations.OpenAPIDefinition;
import io.swagger.v3.oas.annotations.enums.SecuritySchemeType;
import io.swagger.v3.oas.annotations.info.Info;
import io.swagger.v3.oas.annotations.security.SecurityRequirement;
import io.swagger.v3.oas.annotations.security.SecurityScheme;
import org.springframework.boot.SpringApplication;
import org.springframework.boot.autoconfigure.SpringBootApplication;

// gumb Authorize v Swaggerju
@OpenAPIDefinition(info = @Info(title = "Ocene"), security = @SecurityRequirement(name = "zeton"))
@SecurityScheme(name = "zeton", type = SecuritySchemeType.HTTP, scheme = "bearer", bearerFormat = "JWT")
@SpringBootApplication
public class OceneApplication {
    public static void main(String[] args) {
        SpringApplication.run(OceneApplication.class, args);
    }
}
