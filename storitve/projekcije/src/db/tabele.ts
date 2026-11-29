export const ustvariTabele = `
CREATE TABLE IF NOT EXISTS dvorane (
  id              integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  ime             text    NOT NULL UNIQUE CHECK (btrim(ime) <> ''),
  vrste           integer NOT NULL CHECK (vrste > 0),
  sedezev_v_vrsti integer NOT NULL CHECK (sedezev_v_vrsti > 0)
);
`;