const db = require("../db/pool");
const Zanr = require("../models/Zanr");

function veljavenId(id) {
    return Number.isInteger(id) && id > 0 && id <= 2147483647;
}

function napakaZanra(res, error) {
    if (error.code === "23505") {
        return res.status(409).json({napaka: "Ta žanr že obstaja."});
    }

    console.error("Napaka pri obdelavi žanra:", error.message);
    return res.status(500).json({napaka: "Obdelava žanra ni uspela."});
}

async function pridobiZanre(_req, res) {
    try {
        const {rows} = await db.query(
            "SELECT id, ime FROM zanri ORDER BY ime, id",
        );
        return res.json(rows);
    } catch (error) {
        return napakaZanra(res, error);
    }
}

async function dodajZanr(req, res) {
    const ime = req.body?.ime;

    if (typeof ime !== "string" || !ime.trim()) {
        return res.status(400).json({napaka: "Vnesi ime žanra."});
    }

    const zanr = new Zanr({ime});

    try {
        const {rows} = await db.query(
            "INSERT INTO zanri (ime) VALUES ($1) RETURNING id, ime",
            [zanr.ime],
        );

        return res.status(201).json(rows[0]);
    } catch (error) {
        return napakaZanra(res, error);
    }
}

async function posodobiZanr(req, res) {
    const id = Number(req.params.id);
    const ime = req.body?.ime;

    if (!veljavenId(id)) {
        return res.status(400).json({napaka: "Neveljaven ID žanra."});
    }

    if (typeof ime !== "string" || !ime.trim()) {
        return res.status(400).json({napaka: "Vnesi ime žanra."});
    }

    const zanr = new Zanr({ime});

    try {
        const {rows} = await db.query(
            "UPDATE zanri SET ime = $1 WHERE id = $2 RETURNING id, ime",
            [zanr.ime, id],
        );

        if (!rows.length) {
            return res.status(404).json({napaka: "Žanr ne obstaja."});
        }

        return res.json(rows[0]);
    } catch (error) {
        return napakaZanra(res, error);
    }
}

async function izbrisiZanr(req, res) {
    const id = Number(req.params.id);

    if (!veljavenId(id)) {
        return res.status(400).json({napaka: "Neveljaven ID žanra."});
    }

    try {
        const {rowCount} = await db.query("DELETE FROM zanri WHERE id = $1", [
            id,
        ]);

        if (!rowCount) {
            return res.status(404).json({napaka: "Žanr ne obstaja."});
        }

        return res.status(204).end();
    } catch (error) {
        return napakaZanra(res, error);
    }
}

module.exports = {
    pridobiZanre,
    dodajZanr,
    posodobiZanr,
    izbrisiZanr,
};
