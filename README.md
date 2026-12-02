# Kino – mikrostoritve

Spletni kino sestavljen iz mikrostoritev.
Pogodbe API in plan dela so v `docs/`.

## Struktura

| Mapa | Vsebina | Lastnik |
|------|---------|---------|
| `frontend/` | Angular | Tilen |
| `frontend-api/` | Frontend API (Spring Boot) | Tilen |
| `storitve/ocene/` | Ocene (Spring Boot) | Tilen |
| `storitve/uporabniki/` | Uporabniki, JWT (C#) | Blaž |
| `storitve/obvestila/` | Obvestila (C#) | Blaž |
| `storitve/filmi/` | Filmi (Node/JS) | Klemen |
| `storitve/seznam-ogledov/` | Seznam ogledov (Node/JS) | Klemen |
| `storitve/projekcije/` | Projekcije (Node/TS) | Marcel |
| `storitve/vstopnice/` | Vstopnice (Node/TS) | Marcel |

## Baze (Postgres, `init.sql`)

`uporabniki_db`, `obvestila_db`, `filmi_db`, `seznam_ogledov_db`, `ocene_db`, `projekcije_db`, `vstopnice_db`

## Zagon

```bash
cp .env.example .env   # nastavi hesla in JWT_SECRET
docker compose up -d postgres
```

`init.sql` se izvede samo ob prvem zagonu. Če dodaš bazo: `docker compose down -v` in znova zaženi.

## Swagger / OpenAPI

Po `docker compose up -d --build`:

| Storitev | Swagger UI | OpenAPI spec |
|----------|------------|--------------|
| Frontend (Angular) | – (aplikacija: http://localhost:4200) | – |
| Frontend API | http://localhost:5000/docs | http://localhost:5000/v3/api-docs |
| Uporabniki | http://localhost:5001/swagger | http://localhost:5001/openapi/v1.json |
| Obvestila | http://localhost:5002/swagger | http://localhost:5002/openapi/v1.json |
| Filmi | – | http://localhost:3000/openapi.json |
| Seznam ogledov | – | http://localhost:3001/openapi.json |
| Projekcije | http://localhost:5003/docs | http://localhost:5003/openapi.json |
| Vstopnice | http://localhost:5004/docs | http://localhost:5004/openapi.json |
| Ocene | http://localhost:5005/docs | http://localhost:5005/v3/api-docs |

Spec brez UI-ja lahko odpreš v https://editor.swagger.io (File → Import URL).

## Dokumentacija

- Zasnova in tehnični plan (Claude Docs): https://claude.ai/artifact/UXJVTeYGf8ugtP9WVLXaRo
- [docs/plan-dela.md](docs/plan-dela.md) – kaj je treba narediti
- [docs/plan-frontend.md](docs/plan-frontend.md) – plan za Frontend API in Angular

## Kako delamo

- Za vsakiga je ena mapa, naredi si feature branch (`ime/kaj-dela`), pa mergaj v `main` prek PR-ja.
- Ogrodje storitve (projekt, Dockerfile) si vsak naredi sam, pa pol doda svoj blok v `docker-compose.yml`.
- Vsaka storitev ima `/health`, ki vrne `200`.
- Če kdo spremeni API, naj to najprej popravi v dokumentu, da vsi vemo.
- Nastavitve so v okoljskih spremenljivkah: `DATABASE_URL`, `JWT_SECRET` in naslovi drugih storitev (npr. `MOVIES_URL`).
- Kaj je treba narediti piše v [docs/plan-dela.md](docs/plan-dela.md).
