package si.kino.ocene;

import java.util.List;
import org.springframework.data.jpa.repository.JpaRepository;
import org.springframework.data.jpa.repository.Query;

public interface OcenaRepository extends JpaRepository<Ocena, Long> {

    record Povzetek(Double povprecje, Long stevilo) {}

    List<Ocena> findByFilmIdOrderByUstvarjenaDesc(Long filmId);

    @Query("select new si.kino.ocene.OcenaRepository$Povzetek(coalesce(avg(o.ocena), 0), count(o)) from Ocena o where o.filmId = :filmId")
    Povzetek povzetek(Long filmId);
}
