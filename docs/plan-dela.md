# Plan dela

Monorepo z enim `docker-compose.yml`, ki zažene vse storitve in baze. Vsak član dela samo v svojih mapah, spremembe gredo prek vej in pull requestov.

## Kaj rabimo (skupno)

- Repozitorij z `.gitignore` za .NET, Node in Angular
- Postgres v Dockerju in `init.sql` s 7 bazami (že pripravljeno)
- `.env` z `POSTGRES_USER`, `POSTGRES_PASSWORD` in `JWT_SECRET` (ni v repozitoriju, vzorec je `.env.example`)
- Vsaka storitev: `Dockerfile`, Swagger/OpenAPI, `/health`, `DATABASE_URL` iz okolja
- Vsaka storitev preveri JWT (HS256, skupna skrivnost `JWT_SECRET`)

## Skupni dogovori

- Podatki so JSON v camelCase s slovenskimi imeni polj (npr. `filmId`, `uporabnikId`), datumi so ISO 8601 v UTC.
- JWT izda Uporabniki. Vsebina: `sub`, `name`, `vloga`, `iat`, `exp`.
- Naslove drugih storitev beremo iz `<NAME>_URL` (npr. `MOVIES_URL`).
- Dokler storitev ni dokončana, jo klicatelj kliče z navideznimi odgovori po pogodbi.

## Faza 0: dogovori (vsi, 1 dan)

- [ ] Ustvariti repozitorij, `.gitignore` za .NET, Node in Angular
- [ ] Potrditi pogodbe API (JSON oblike in kode napak)
- [ ] Določiti porte, imena okoljskih spremenljivk in skupno skrivnost za JWT
- [ ] Napisati `init.sql` in `docker-compose.yml` s Postgresom (Marcel)

## Faza 1: samostojne storitve (brez klicev med njimi)

- [ ] Tilen: Ocene (CRUD) in ogrodje Frontend API z navideznimi odgovori
- [ ] Blaž: Uporabniki (registracija, prijava, JWT) in Obvestila
- [ ] Klemen: Filmi in Seznam ogledov
- [ ] Marcel: dvorane, Projekcije in Vstopnice (nakup brez klica na Projekcije)
- [ ] Vsaka storitev ima Swagger/OpenAPI in `Dockerfile`

## Faza 2: klici med storitvami

- [ ] Marcel: Projekcije → Filmi (`GET /filmi/{id}`), shranjevanje `film_naslov` in `konec`
- [ ] Marcel: Vstopnice → Projekcije (`GET /projekcije/{id}`) in unikatna omejitev (`409`)
- [ ] Marcel: Vstopnice → Obvestila (`POST /obvestila`)

## Faza 3: Frontend API in Angular

- [ ] Tilen: preverjanje JWT in posredovanje glave `Authorization`
- [ ] Tilen: združevalni endpointi (`/api/filmi/{id}`, `/api/projekcije/{id}/sedezi`, `/api/moje-vstopnice`)
- [ ] Tilen: Angular: prijava, seznam filmov, podrobnosti, izbira sedeža, moje vstopnice

## Faza 4: zaključek

- [ ] Celoten sistem se zagna z `docker compose up`
- [ ] Preizkus hkratnega nakupa istega sedeža (en uspe, drugi dobi `409`)
- [ ] README s shemo in navodili za zagon, besedilo za oddajo
