CREATE TABLE IF NOT EXISTS seznam_ogledov (
    id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    uporabnik_id integer NOT NULL CHECK (uporabnik_id > 0),
    film_id integer NOT NULL CHECK (film_id > 0),
    UNIQUE (uporabnik_id, film_id)
);