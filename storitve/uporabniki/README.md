# Uporabniki

Registracija, prijava, izdaja žetona JWT in profil uporabnika (.NET 10, Postgres, baza `uporabniki_db`).

## Zagon

V korenu repozitorija:

```bash
cp .env.example .env   # nastavi POSTGRES_PASSWORD in JWT_SECRET
docker compose up -d --build uporabniki
```

Swagger: <http://localhost:5001/swagger>. Iz drugih vsebnikov: `http://uporabniki:8080`.

Migracije se izvedejo ob zagonu.

## Nastavitve

| Spremenljivka | Obvezna | Opis |
|---|---|---|
| `DATABASE_URL` | da | `postgres://uporabnik:geslo@streznik:5432/baza`, brez parametrov; posebni znaki morajo biti URL-kodirani |
| `JWT_SECRET` | da | skupna skrivnost vseh storitev, vsaj 32 bajtov |
| `ADMIN_EMAIL` | ne | email admina |
| `ADMIN_PASSWORD` | ne | geslo admina, 8-128 znakov |

`docker-compose.yml` sestavi `DATABASE_URL` iz `POSTGRES_USER` in `POSTGRES_PASSWORD`, zato geslo tam ne sme imeti znakov `@ : / # ? %`.

Admin nastane ob zagonu, če sta nastavljeni obe spremenljivki. Če je nastavljena samo ena, se storitev ne zažene. Obstoječ uporabnik s tem emailom ne postane admin, geslo obstoječega admina se ne spremeni.

## API

| Metoda in pot | Dostop | Zahteva | Odgovori |
|---|---|---|---|
| `POST /uporabniki/registracija` | javno | `ime`, `email`, `geslo` | `201`, `400`, `409` email je zaseden |
| `POST /uporabniki/prijava` | javno | `email`, `geslo` | `200`, `400`, `401` |
| `GET /uporabniki/{id}` | lastnik ali admin | | `200`, `401`, `403`, `404` |
| `GET /health` | javno | | `200` |

- Registracija: `ime` do 100 znakov, `email` do 254 znakov, `geslo` 8-128 znakov. Vloga je vedno `uporabnik`.
- Email se shrani obrezan in z malimi črkami.
- `201` in profil vrneta `{ id, ime, email, vloga }`, prijava vrne `{ zeton, potece }`.
- `403` dobi uporabnik za tuj ID, tudi če ta ne obstaja; `404` zato vidi samo admin.
- Napake so `ProblemDetails`, pri `400` so sporočila v `errors`.

## Žeton

HS256 s skupnim `JWT_SECRET`, veljaven 2 uri. Pošilja se v glavi `Authorization: Bearer <zeton>`.

| Trditev | Vsebina |
|---|---|
| `sub` | ID uporabnika (niz) |
| `name` | ime |
| `vloga` | `uporabnik` ali `admin` |
| `iat`, `nbf`, `exp` | čas izdaje in poteka |

Žeton nima `iss` in `aud`, zato ju pri preverjanju izklopite. Primer: [PreverjanjeZetonov.cs](src/Uporabniki/Auth/PreverjanjeZetonov.cs).

## Testi

Potrebujeta se .NET 10 SDK in zagnan Docker (testi ustvarijo začasen Postgres).

```bash
dotnet test storitve/uporabniki/Uporabniki.slnx
```

## Omejitve

Brez osveževalnih žetonov in brez omejevanja poskusov prijave. Migracije ob zagonu predvidevajo eno instanco.
