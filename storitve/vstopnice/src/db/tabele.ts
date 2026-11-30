export const ustvariTabele = `
CREATE TABLE IF NOT EXISTS vstopnice (
  id            integer      GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  uporabnik_id  integer      NOT NULL CHECK (uporabnik_id > 0),
  projekcija_id integer      NOT NULL CHECK (projekcija_id > 0),
  vrsta         integer      NOT NULL CHECK (vrsta > 0),
  sedez         integer      NOT NULL CHECK (sedez > 0),
  cena          numeric(6,2) NOT NULL CHECK (cena >= 0),
  unovcena      boolean      NOT NULL DEFAULT false,
  ustvarjeno    timestamptz  NOT NULL DEFAULT now(),
  -- sedež se proda samo enkrat
  CONSTRAINT vstopnice_sedez_unikaten UNIQUE (projekcija_id, vrsta, sedez)
);

CREATE INDEX IF NOT EXISTS vstopnice_uporabnik_idx ON vstopnice (uporabnik_id);
`;