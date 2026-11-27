# Kino – mikrostoritve

Spletni kino sestavljen iz mikrostoritev.
Pogodbe API in plan dela so v `docs/`.

## Struktura

| Mapa | Vsebina | Lastnik |
|------|---------|---------|
| `frontend/` | Angular | Tilen |
| `frontend-api/` | Frontend API (C#) | Tilen |
| `storitve/ocene/` | Ocene (C#) | Tilen |
| `storitve/uporabniki/` | Uporabniki, JWT (C#) | Blaž |
| `storitve/obvestila/` | Obvestila (C#) | Blaž |
| `storitve/filmi/` | Filmi (Node/TS) | Klemen |
| `storitve/seznam-ogledov/` | Seznam ogledov (Node/TS) | Klemen |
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

## Kako delamo

- Za vsakiga je ena mapa, naredi si feature branch (`ime/kaj-dela`), pa mergaj v `main` prek PR-ja.
- Ogrodje storitve (projekt, Dockerfile) si vsak naredi sam, pa pol doda svoj blok v `docker-compose.yml`.
- Vsaka storitev ima `/health`, ki vrne `200`.
- Če kdo spremeni API, naj to najprej popravi v dokumentu, da vsi vemo.
- Nastavitve so v okoljskih spremenljivkah: `DATABASE_URL`, `JWT_SECRET` in naslovi drugih storitev (npr. `MOVIES_URL`).
- Kaj je treba narediti piše v [docs/plan-dela.md](docs/plan-dela.md).
