CREATE TABLE IF NOT EXISTS filmi (
    id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    naslov text NOT NULL CHECK (btrim(naslov) <> ''),
    opis text NOT NULL,
    trajanje_minut integer NOT NULL CHECK (trajanje_minut > 0)
);

CREATE TABLE IF NOT EXISTS zanri (
    id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    ime text NOT NULL UNIQUE CHECK (btrim(ime) <> '')
);

CREATE TABLE IF NOT EXISTS film_zanri (
    film_id integer NOT NULL REFERENCES filmi(id) ON DELETE CASCADE,
    zanr_id integer NOT NULL REFERENCES zanri(id) ON DELETE CASCADE,
    PRIMARY KEY (film_id, zanr_id)
);