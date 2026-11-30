export const ustvariTabele = `
CREATE EXTENSION IF NOT EXISTS btree_gist;

CREATE TABLE IF NOT EXISTS dvorane (
  id              integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  ime             text    NOT NULL UNIQUE CHECK (btrim(ime) <> ''),
  vrste           integer NOT NULL CHECK (vrste > 0),
  sedezev_v_vrsti integer NOT NULL CHECK (sedezev_v_vrsti > 0)
);

CREATE TABLE IF NOT EXISTS projekcije (
  id          integer      GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  film_id     integer      NOT NULL CHECK (film_id > 0),
  film_naslov text         NOT NULL CHECK (btrim(film_naslov) <> ''),
  dvorana_id  integer      NOT NULL REFERENCES dvorane(id) ON DELETE RESTRICT,
  zacetek     timestamptz  NOT NULL,
  konec       timestamptz  NOT NULL,
  cena        numeric(6,2) NOT NULL CHECK (cena >= 0),
  CHECK (konec > zacetek),
  -- v isti dvorani se termina ne smeta prekrivati ([) = konec ene je lahko začetek druge)
  CONSTRAINT projekcije_brez_prekrivanja
    EXCLUDE USING gist (dvorana_id WITH =, tstzrange(zacetek, konec) WITH &&)
);

CREATE INDEX IF NOT EXISTS projekcije_dvorana_zacetek_idx ON projekcije (dvorana_id, zacetek);
CREATE INDEX IF NOT EXISTS projekcije_film_idx ON projekcije (film_id);
`;