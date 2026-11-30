package si.kino.ocene.model;

import jakarta.persistence.*;
import java.time.Instant;
import lombok.Getter;
import lombok.Setter;
import org.hibernate.annotations.ColumnDefault;

@Entity
@Table(name = "ocene", uniqueConstraints = @UniqueConstraint(columnNames = {"film_id", "uporabnik_id"}))
@Getter
@Setter
public class Ocena {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private Long id;

    @Column(nullable = false)
    private Long filmId;

    @Column(nullable = false)
    private Long uporabnikId;

    @Column(nullable = false)
    private Integer ocena;

    @Column(length = 2000)
    private String komentar;

    @Column(nullable = false)
    private Instant ustvarjena = Instant.now();

    @ColumnDefault("false")
    private boolean skrita;
}
