# Uporabniki

Registracija, prijava, izdaja žetona JWT in upravljanje uporabnikov (ASP.NET Core na .NET 10, Postgres, baza `uporabniki_db`).

## Zagon

V korenu repozitorija:

```bash
cp .env.example .env   # nastavi POSTGRES_PASSWORD in JWT_SECRET
docker compose up -d --build uporabniki
```

Swagger: <http://localhost:5001/swagger>, OpenAPI: <http://localhost:5001/openapi/v1.json>. Iz drugih vsebnikov: `http://uporabniki:8080`.

Compose zažene tudi storitev [Obvestila](../obvestila/README.md), ki jo Uporabniki kličejo ob izbrisu.

Migracije se izvedejo ob zagonu.

## Nastavitve

| Spremenljivka | Obvezna | Opis |
|---|---|---|
| `DATABASE_URL` | da | `postgres://uporabnik:geslo@streznik:5432/baza`, brez parametrov; posebni znaki morajo biti URL-kodirani |
| `JWT_SECRET` | da | skupna skrivnost vseh storitev, vsaj 32 bajtov |
| `NOTIFICATIONS_URL` | da | naslov storitve Obvestila, npr. `http://obvestila:8080` |
| `RABBITMQ_URL` | ne | `amqp://uporabnik:geslo@streznik:5672`; brez nje gredo logi samo v konzolo |
| `ADMIN_EMAIL` | ne | email admina |
| `ADMIN_PASSWORD` | ne | geslo admina, 8-128 znakov |

`docker-compose.yml` sestavi `DATABASE_URL` iz `POSTGRES_USER` in `POSTGRES_PASSWORD`, zato geslo tam ne sme imeti znakov `@ : / # ? %`.

Admin nastane ob zagonu, če sta nastavljeni obe spremenljivki. Če je nastavljena samo ena, se storitev ne zažene. Obstoječ uporabnik s tem emailom ne postane admin, geslo obstoječega admina se ne spremeni.

## API

| Metoda in pot | Dostop | Zahteva | Odgovori |
|---|---|---|---|
| `POST /uporabniki/registracija` | javno | `ime`, `email`, `geslo` | `201`, `400`, `409` email je zaseden |
| `POST /uporabniki/prijava` | javno | `email`, `geslo` | `200`, `400`, `401` |
| `GET /uporabniki?stran=&velikost=` | admin | | `200` seznam po ID-ju, `400`, `401`, `403` |
| `GET /uporabniki/{id}` | lastnik ali admin | | `200`, `401`, `403`, `404` |
| `PUT /uporabniki/{id}` | lastnik ali admin | `ime`, `email` | `200`, `400`, `401`, `403`, `404`, `409` email je zaseden |
| `PUT /uporabniki/{id}/geslo` | samo lastnik | `staroGeslo`, `novoGeslo` | `204`, `400`, `401`, `403`, `404` |
| `DELETE /uporabniki/{id}` | lastnik ali admin | | `204`, `401`, `403`, `404`, `503` |
| `DELETE /uporabniki?id=1&id=2` | admin | | `204`, `400`, `401`, `403`, `503` |
| `GET /health` | javno | | `200` |

- Registracija: `ime` do 100 znakov, `email` do 254 znakov, `geslo` 8-128 znakov. Vloga je vedno `uporabnik`.
- Email se shrani obrezan in z malimi črkami.
- `201`, profil, posodobitev in seznam vračajo `{ id, ime, email, vloga }`, prijava vrne `{ zeton, potece }`.
- `PUT /uporabniki/{id}` zamenja ime in email, za oba veljajo pravila registracije. Vloge ni mogoče spremeniti.
- Napačno trenutno geslo vrne `400` z napako pri `staroGeslo`, ker je žeton veljaven.
- `stran` je privzeto 1, `velikost` privzeto 50 in največ 100.
- Skupinski izbris sprejme od 1 do 100 ID-jev, neobstoječe prezre.
- `403` dobi uporabnik za tuj ID, tudi če ta ne obstaja; `404` zato vidi samo admin.
- Napake so `ProblemDetails`, pri `400` so sporočila v `errors`.

## Povezava z Obvestili

Ob izbrisu Uporabniki najprej pokličejo `DELETE /obvestila?uporabnikId=` in posredujejo glavo `Authorization` iz zahteve. Šele po uspešnem odgovoru izbrišejo uporabnika. Če Obvestila zahtevo zavrnejo ali ne odgovorijo v 5 sekundah, vrnejo `503`, uporabnik ostane in izbris se lahko ponovi.

## Beleženje

Vsak klic (razen `/health`, `/swagger` in `/openapi`) se izpiše v konzolo in pošlje v RabbitMQ na exchange `kino.logs`, v obliki, dogovorjeni s storitvijo [logi](../logi/README.md):

```text
2026-12-16 16:26:04,797 INFO http://localhost:5001/uporabniki Correlation: 123 [uporabniki] - <* Klic storitve GET /uporabniki - 200 (12 ms) *>
```

- Raven: 2xx in 3xx `INFO`, 4xx `WARN`, 5xx `ERROR`.
- `Correlation-ID` se prevzame iz zahteve, sicer ustvari nov, in se vrne v odgovoru. Klic storitve Obvestila dobi isti ID.
- Beležijo se tudi registracija, prijava (tudi neuspešna), spremembe profila in gesla ter izbrisi. Gesla, žetoni, emaili in vsebina sporočil se ne beležijo.
- Med izpadom RabbitMQ storitev deluje naprej, v pomnilniku počaka največ 1000 najnovejših logov.
- Dogodki brez zahteve (npr. zagon) gredo samo v konzolo.

## Žeton

HS256 s skupnim `JWT_SECRET`, veljaven 2 uri. Pošilja se v glavi `Authorization: Bearer <zeton>`.

| Trditev | Vsebina |
|---|---|
| `sub` | ID uporabnika (niz) |
| `name` | ime |
| `vloga` | `uporabnik` ali `admin` |
| `iat`, `nbf`, `exp` | čas izdaje in poteka |

Žeton nima `iss` in `aud`, zato ju pri preverjanju izklopite. Uporabniki in Obvestila pri poteku dovolijo največ 30 sekund odstopanja ur. Primer: [PreverjanjeZetonov.cs](src/Uporabniki/Auth/PreverjanjeZetonov.cs).

## Testi

Potrebujeta se .NET 10 SDK in zagnan Docker (testi ustvarijo začasen Postgres).

```bash
dotnet test storitve/uporabniki/Uporabniki.slnx
```

## Omejitve

Brez osveževalnih žetonov in brez omejevanja poskusov prijave. Migracije ob zagonu predvidevajo eno instanco.

Žeton izbrisanega uporabnika velja do poteka, sprememba imena pa se v žetonu pozna šele po novi prijavi. Obvestilo, ustvarjeno med samim izbrisom, lahko ostane. Če admin spremeni svoj email ali se izbriše, ga storitev ob naslednjem zagonu znova ustvari iz `ADMIN_EMAIL`.
