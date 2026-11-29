const db = require("../db/pool");
const Film = require("../models/Film");

const izberiFilme = `
  SELECT f.id, f.naslov, f.opis, f.trajanje_minut AS "trajanjeMinut",
         ARRAY(
           SELECT z.zanr_id
           FROM film_zanri z
           WHERE z.film_id = f.id
           ORDER BY z.zanr_id
         ) AS "zanrIds"
  FROM filmi f
`;

function veljavnoPozitivnoCeloStevilo(vrednost) {
    return Number.isInteger(vrednost) && vrednost > 0 && vrednost <= 2147483647;
}

function napakaStreznika(res, error) {
    console.error("Napaka pri obdelavi filma:", error.message);
    return res.status(500).json({napaka: "Obdelava filma ni uspela."});
}

async function pridobiFilme(_req, res) {
    try {
        const {rows} = await db.query(`${izberiFilme} ORDER BY f.id`);
        return res.json(rows);
    } catch (error) {
        return napakaStreznika(res, error);
    }
}

async function pridobiFilm(req, res) {
    const id = Number(req.params.id);

    if (!veljavnoPozitivnoCeloStevilo(id)) {
        return res.status(400).json({napaka: "Neveljaven ID filma."});
    }

    try {
        const {rows} = await db.query(`${izberiFilme} WHERE f.id = $1`, [id]);

        if (!rows.length) {
            return res.status(404).json({napaka: "Film ne obstaja."});
        }

        return res.json(rows[0]);
    } catch (error) {
        return napakaStreznika(res, error);
    }
}

async function shraniFilm(req, res, id = null) {
    const {naslov, opis, trajanjeMinut, zanrIds = []} = req.body ?? {};

    if (
        typeof naslov !== "string" ||
        !naslov.trim() ||
        typeof opis !== "string" ||
        !veljavnoPozitivnoCeloStevilo(trajanjeMinut) ||
        !Array.isArray(zanrIds) ||
        !zanrIds.every(veljavnoPozitivnoCeloStevilo)
    ) {
        return res.status(400).json({napaka: "Neveljavni podatki o filmu."});
    }

    const film = new Film({
        naslov: naslov.trim(),
        opis: opis.trim(),
        trajanjeMinut,
        zanrIds: [...new Set(zanrIds)].sort((a, b) => a - b),
    });

    try {
        const client = await db.connect();

        try {
            await client.query("BEGIN");

            const vrednosti = [film.naslov, film.opis, film.trajanjeMinut];
            const rezultat =
                id === null
                    ? await client.query(
                          `INSERT INTO filmi (naslov, opis, trajanje_minut)
           VALUES ($1, $2, $3) RETURNING id`,
                          vrednosti,
                      )
                    : await client.query(
                          `UPDATE filmi
           SET naslov = $1, opis = $2, trajanje_minut = $3
           WHERE id = $4 RETURNING id`,
                          [...vrednosti, id],
                      );

            if (!rezultat.rows.length) {
                await client.query("ROLLBACK");
                return res.status(404).json({napaka: "Film ne obstaja."});
            }

            const filmId = rezultat.rows[0].id;

            if (id !== null) {
                await client.query(
                    "DELETE FROM film_zanri WHERE film_id = $1",
                    [filmId],
                );
            }

            await client.query(
                `INSERT INTO film_zanri (film_id, zanr_id)
         SELECT $1, unnest($2::integer[])`,
                [filmId, film.zanrIds],
            );

            await client.query("COMMIT");
            return res
                .status(id === null ? 201 : 200)
                .json({id: filmId, ...film});
        } catch (error) {
            await client.query("ROLLBACK");
            throw error;
        } finally {
            client.release();
        }
    } catch (error) {
        if (error.code === "23503") {
            return res
                .status(400)
                .json({napaka: "Eden od izbranih žanrov ne obstaja."});
        }

        return napakaStreznika(res, error);
    }
}

function dodajFilm(req, res) {
    return shraniFilm(req, res);
}

function posodobiFilm(req, res) {
    const id = Number(req.params.id);

    if (!veljavnoPozitivnoCeloStevilo(id)) {
        return res.status(400).json({napaka: "Neveljaven ID filma."});
    }

    return shraniFilm(req, res, id);
}

async function izbrisiFilm(req, res) {
    const id = Number(req.params.id);

    if (!veljavnoPozitivnoCeloStevilo(id)) {
        return res.status(400).json({napaka: "Neveljaven ID filma."});
    }

    try {
        const {rowCount} = await db.query("DELETE FROM filmi WHERE id = $1", [
            id,
        ]);

        if (!rowCount) {
            return res.status(404).json({napaka: "Film ne obstaja."});
        }

        return res.status(204).end();
    } catch (error) {
        return napakaStreznika(res, error);
    }
}

module.exports = {
    pridobiFilme,
    pridobiFilm,
    dodajFilm,
    posodobiFilm,
    izbrisiFilm,
};
