package si.kino.ocene.repository;

import java.util.List;
import org.springframework.data.jpa.repository.JpaRepository;
import org.springframework.data.jpa.repository.Query;
import si.kino.ocene.dto.Povzetek;
import si.kino.ocene.dto.PovzetekFilma;
import si.kino.ocene.model.Ocena;

public interface OcenaRepository extends JpaRepository<Ocena, Long> {

    List<Ocena> findByFilmIdAndSkritaFalseOrderByUstvarjenaDesc(Long filmId);

    @Query("select new si.kino.ocene.dto.Povzetek(coalesce(avg(o.ocena), 0), count(o)) from Ocena o where o.filmId = :filmId and o.skrita = false")
    Povzetek povzetek(Long filmId);

    @Query("select new si.kino.ocene.dto.PovzetekFilma(o.filmId, avg(o.ocena), count(o)) from Ocena o where o.filmId in :filmIds and o.skrita = false group by o.filmId")
    List<PovzetekFilma> povzetki(List<Long> filmIds);
}
