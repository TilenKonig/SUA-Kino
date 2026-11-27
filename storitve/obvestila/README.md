# Obvestila

Ustvarjanje in branje obvestil uporabnikov (.NET 10, Postgres, baza `obvestila_db`).

## Zagon

V korenu repozitorija:

```bash
cp .env.example .env   # nastavi POSTGRES_PASSWORD in JWT_SECRET
docker compose up -d --build obvestila
```

Swagger: <http://localhost:5002/swagger>. Iz drugih vsebnikov: `http://obvestila:8080`.

Migracije se izvedejo ob zagonu.

## Nastavitve

| Spremenljivka | Obvezna | Opis |
|---|---|---|
| `DATABASE_URL` | da | `postgres://uporabnik:geslo@streznik:5432/baza`, brez parametrov; posebni znaki morajo biti URL-kodirani |
| `JWT_SECRET` | da | ista skrivnost kot v storitvi Uporabniki, vsaj 32 bajtov |

`docker-compose.yml` sestavi `DATABASE_URL` iz `POSTGRES_USER` in `POSTGRES_PASSWORD`, zato geslo tam ne sme imeti znakov `@ : / # ? %`.

## API

Poti `/obvestila` zahtevajo žeton iz storitve [Uporabniki](../uporabniki/README.md) v glavi `Authorization: Bearer <zeton>`. Dostop ima lastnik (`sub` je enak `uporabnikId`) ali admin.

| Metoda in pot | Zahteva | Odgovori |
|---|---|---|
| `POST /obvestila` | `uporabnikId`, `sporocilo` | `201`, `400`, `401`, `403` |
| `GET /obvestila?uporabnikId=` | | `200` seznam, najnovejša prva, `400`, `401`, `403` |
| `GET /health` | brez žetona | `200` |

- `uporabnikId` je pozitivno celo število, `sporocilo` obvezno, do 500 znakov.
- Obvestilo: `{ id, uporabnikId, sporocilo, ustvarjeno }`, čas je v UTC.
- Napake so `ProblemDetails`, pri `400` so sporočila v `errors`.

## Za klice iz drugih storitev

Pošljite uporabnikovo glavo `Authorization`. Če obvestilo ne uspe, naj glavna operacija (npr. nakup vstopnice) vseeno uspe.

## Testi

Potrebujeta se .NET 10 SDK in zagnan Docker (testi ustvarijo začasen Postgres).

```bash
dotnet test storitve/obvestila/Obvestila.slnx
```

## Omejitve

Obstoj uporabnika se ne preverja, seznam nima ostranjevanja, ponovljen klic ustvari novo obvestilo. Migracije ob zagonu predvidevajo eno instanco.
