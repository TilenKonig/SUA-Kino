const db = require('../db/pool');
const VnosNaSeznam = require('../models/VnosNaSeznam');

const stolpci = 'id, uporabnik_id AS "uporabnikId", film_id AS "filmId"';

function veljavenId(id) {
  return Number.isInteger(id) && id > 0 && id <= 2147483647;
}

function preberiId(vrednost) {
  if (typeof vrednost !== 'string' || !/^[0-9]+$/.test(vrednost)) {
    return null;
  }

  const id = Number(vrednost);
  return veljavenId(id) ? id : null;
}

function napaka(res, status, sporocilo) {
  return res.status(status).json({ napaka: sporocilo });
}

async function preveriFilm(filmId, res, correlationId) {
  try {
    const url = new URL(`/filmi/${filmId}`, process.env.MOVIES_URL);
    const odgovor = await fetch(url, {
      signal: AbortSignal.timeout(3000),
      headers: {
      'Correlation-ID': correlationId,
  },
    });

    const status = odgovor.status;
    await odgovor.body?.cancel();

    if (status === 200) {
      return true;
    }

    if (status === 404) {
      napaka(res, 422, 'Film ne obstaja.');
      return false;
    }

    console.error('Storitev Filmi je vrnila status:', status);
  } catch (error) {
    console.error('Preverjanje filma ni uspelo:', error.message);
  }

  napaka(res, 503, 'Storitev Filmi trenutno ni dosegljiva.');
  return false;
}

function zUporabnikom(izvedi) {
  return async (req, res) => {
    const uporabnikId = preberiId(req.uporabnik?.sub);

    if (uporabnikId === null) {
      return napaka(res, 401, 'Žeton nima veljavnega ID-ja uporabnika.');
    }

    try {
      return await izvedi(req, res, uporabnikId);
    } catch (error) {
      if (error.code === '23505') {
        return napaka(res, 409, 'Film je že na tvojem seznamu.');
      }

      console.error('Napaka v Seznamu ogledov:', error.message);
      return napaka(res, 500, 'Obdelava seznama ni uspela.');
    }
  };
}

const pridobiSeznam = zUporabnikom(async (req, res, uporabnikId) => {
  if (req.query.userId !== undefined) {
    const zahtevaniId = preberiId(req.query.userId);

    if (zahtevaniId === null) {
      return napaka(res, 400, 'Neveljaven userId.');
    }

    if (zahtevaniId !== uporabnikId) {
      return napaka(res, 403, 'Dostopaš lahko samo do svojega seznama.');
    }
  }

  const { rows } = await db.query(
    `SELECT ${stolpci}
     FROM seznam_ogledov
     WHERE uporabnik_id = $1
     ORDER BY id`,
    [uporabnikId]
  );

  return res.json(rows);
});

const pridobiVnos = zUporabnikom(async (req, res, uporabnikId) => {
  const id = preberiId(req.params.id);

  if (id === null) {
    return napaka(res, 400, 'Neveljaven ID vnosa.');
  }

  const { rows } = await db.query(
    `SELECT ${stolpci}
     FROM seznam_ogledov
     WHERE id = $1 AND uporabnik_id = $2`,
    [id, uporabnikId]
  );

  if (rows.length === 0) {
    return napaka(res, 404, 'Vnos ne obstaja.');
  }

  return res.json(rows[0]);
});

const dodajVnos = zUporabnikom(async (req, res, uporabnikId) => {
  const filmId = req.body?.filmId;

  if (!veljavenId(filmId)) {
    return napaka(res, 400, 'Neveljaven filmId.');
  }

  if (!(await preveriFilm(filmId, res, req.correlationId))) {
    return;
  }

  const vnos = new VnosNaSeznam({ uporabnikId, filmId });

  const { rows } = await db.query(
    `INSERT INTO seznam_ogledov (uporabnik_id, film_id)
     VALUES ($1, $2)
     RETURNING ${stolpci}`,
    [vnos.uporabnikId, vnos.filmId]
  );

  return res.status(201).json(rows[0]);
});

const posodobiVnos = zUporabnikom(async (req, res, uporabnikId) => {
  const id = preberiId(req.params.id);
  const filmId = req.body?.filmId;

  if (id === null || !veljavenId(filmId)) {
    return napaka(res, 400, 'Neveljaven ID vnosa ali filmId.');
  }

  if (!(await preveriFilm(filmId, res, req.correlationId))) {
    return;
  }

  const { rows } = await db.query(
    `UPDATE seznam_ogledov
     SET film_id = $3
     WHERE id = $1 AND uporabnik_id = $2
     RETURNING ${stolpci}`,
    [id, uporabnikId, filmId]
  );

  if (rows.length === 0) {
    return napaka(res, 404, 'Vnos ne obstaja.');
  }

  return res.json(rows[0]);
});

const izbrisiVnos = zUporabnikom(async (req, res, uporabnikId) => {
  const id = preberiId(req.params.id);

  if (id === null) {
    return napaka(res, 400, 'Neveljaven ID vnosa.');
  }

  const { rowCount } = await db.query(
    'DELETE FROM seznam_ogledov WHERE id = $1 AND uporabnik_id = $2',
    [id, uporabnikId]
  );

  if (rowCount === 0) {
    return napaka(res, 404, 'Vnos ne obstaja.');
  }

  return res.status(204).end();
});

const izprazniSeznam = zUporabnikom(async (_req, res, uporabnikId) => {
  await db.query(
    'DELETE FROM seznam_ogledov WHERE uporabnik_id = $1',
    [uporabnikId]
  );

  return res.status(204).end();
});

module.exports = {
  pridobiSeznam,
  pridobiVnos,
  dodajVnos,
  posodobiVnos,
  izbrisiVnos,
  izprazniSeznam,
};