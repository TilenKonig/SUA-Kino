# Obvestila

Upravljanje obvestil uporabnikov (ASP.NET Core na .NET 10, Postgres, baza `obvestila_db`).

## Zagon

V korenu repozitorija:

```bash
cp .env.example .env   # nastavi POSTGRES_PASSWORD in JWT_SECRET
docker compose up -d --build obvestila
```

Swagger: <http://localhost:5002/swagger>, OpenAPI: <http://localhost:5002/openapi/v1.json>. Iz drugih vsebnikov: `http://obvestila:8080`.

Migracije se izvedejo ob zagonu.

## Nastavitve

| Spremenljivka | Obvezna | Opis |
|---|---|---|
| `DATABASE_URL` | da | `postgres://uporabnik:geslo@streznik:5432/baza`, brez parametrov; posebni znaki morajo biti URL-kodirani |
| `JWT_SECRET` | da | ista skrivnost kot v storitvi Uporabniki, vsaj 32 bajtov |
| `RABBITMQ_URL` | ne | `amqp://uporabnik:geslo@streznik:5672`; brez nje gredo logi samo v konzolo |

`docker-compose.yml` sestavi `DATABASE_URL` iz `POSTGRES_USER` in `POSTGRES_PASSWORD`, zato geslo tam ne sme imeti znakov `@ : / # ? %`.

## API

Poti `/obvestila` zahtevajo žeton iz storitve [Uporabniki](../uporabniki/README.md) v glavi `Authorization: Bearer <zeton>`. Lastnik je uporabnik, katerega `sub` je enak `uporabnikId`.

| Metoda in pot | Dostop | Zahteva | Odgovori |
|---|---|---|---|
| `POST /obvestila` | lastnik ali admin | `uporabnikId`, `sporocilo` | `201`, `400`, `401`, `403` |
| `POST /obvestila/skupinsko` | admin | `prejemniki`, `sporocilo` | `201` seznam, `400`, `401`, `403` |
| `GET /obvestila?uporabnikId=&stran=&velikost=` | lastnik ali admin | | `200` seznam, najnovejša prva, `400`, `401`, `403` |
| `GET /obvestila/{id}` | lastnik ali admin | | `200`, `401`, `404` |
| `PUT /obvestila/{id}` | admin | `sporocilo` | `200`, `400`, `401`, `403`, `404` |
| `PUT /obvestila/{id}/prebrano` | lastnik ali admin | `prebrano` | `200`, `400`, `401`, `404` |
| `DELETE /obvestila/{id}` | lastnik ali admin | | `204`, `401`, `404` |
| `DELETE /obvestila?uporabnikId=1&uporabnikId=2` | lastnik (samo svoj ID) ali admin | | `204`, `400`, `401`, `403` |
| `GET /health` | brez žetona | | `200` |

- `uporabnikId` je pozitivno celo število, `sporocilo` obvezno, do 500 znakov.
- Obvestilo: `{ id, uporabnikId, sporocilo, ustvarjeno, prebrano }`, čas je v UTC.
- `stran` je privzeto 1, `velikost` privzeto 50 in največ 100.
- `prejemniki` je seznam od 1 do 100 ID-jev, vsak dobi eno obvestilo. Enako velja za število ID-jev pri izbrisu.
- Tuje obvestilo po ID-ju vrne `404`, enako kot neobstoječe.
- Napake so `ProblemDetails`, pri `400` so sporočila v `errors`.

## Za klice iz drugih storitev

Pošljite uporabnikovo glavo `Authorization`. Če obvestilo ne uspe, naj glavna operacija (npr. nakup vstopnice) vseeno uspe.

Storitev [Uporabniki](../uporabniki/README.md) ob izbrisu uporabnika pokliče `DELETE /obvestila?uporabnikId=`.

## Beleženje

Vsak klic (razen `/health`, `/swagger` in `/openapi`) se izpiše v konzolo in pošlje v RabbitMQ na exchange `kino.logs`, v obliki, dogovorjeni s storitvijo [logi](../logi/README.md):

```text
2026-12-16 16:26:04,797 INFO http://localhost:5002/obvestila Correlation: 123 [obvestila] - <* Klic storitve GET /obvestila - 200 (12 ms) *>
```

- Raven: 2xx in 3xx `INFO`, 4xx `WARN`, 5xx `ERROR`.
- `Correlation-ID` se prevzame iz zahteve, sicer ustvari nov, in se vrne v odgovoru.
- Beležijo se tudi ustvarjanje, spremembe in izbrisi obvestil. Gesla, žetoni, emaili in vsebina sporočil se ne beležijo.
- Med izpadom RabbitMQ storitev deluje naprej, v pomnilniku počaka največ 1000 najnovejših logov.
- Dogodki brez zahteve (npr. zagon) gredo samo v konzolo.

## Testi

Potrebujeta se .NET 10 SDK in zagnan Docker (testi ustvarijo začasen Postgres).

```bash
dotnet test storitve/obvestila/Obvestila.slnx
```

## Omejitve

Obstoj uporabnika se ne preverja, ponovljen klic ustvari novo obvestilo. Migracije ob zagonu predvidevajo eno instanco.
