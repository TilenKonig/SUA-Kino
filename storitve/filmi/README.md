# Filmi

Mikrostoritev za upravljanje kataloga filmov in žanrov. Podatke hrani v PostgreSQL v bazi `filmi_db`.

## Zagon

V korenu repozitorija zaženi:

```powershell
docker compose up --build -d filmi
```

Storitev je dostopna na `http://localhost:3000`. Docker Compose ji poda `DATABASE_URL` in `JWT_SECRET`. Ob zagonu storitev ustvari manjkajoče tabele.

## Endpointi

| Metoda | Pot | Dostop | Telo zahteve | Uspešen odgovor |
|---|---|---|---|---|
| GET | `/health` | Javno | — | `200` – `{"status":"ok"}` |
| GET | `/openapi.json` | Javno | — | `200` – dokumentacija OpenAPI |
| GET | `/filmi` | Javno | — | `200` – seznam filmov |
| GET | `/filmi/{id}` | Javno | — | `200` – film |
| POST | `/filmi` | Admin | `naslov`, `opis`, `trajanjeMinut`, opcijsko `zanrIds` | `201` – ustvarjen film |
| PUT | `/filmi/{id}` | Admin | `naslov`, `opis`, `trajanjeMinut`, opcijsko `zanrIds` | `200` – posodobljen film |
| DELETE | `/filmi/{id}` | Admin | — | `204` – brez telesa |
| GET | `/zanri` | Javno | — | `200` – seznam žanrov |
| POST | `/zanri` | Admin | `ime` | `201` – ustvarjen žanr |
| PUT | `/zanri/{id}` | Admin | `ime` | `200` – posodobljen žanr |
| DELETE | `/zanri/{id}` | Admin | — | `204` – brez telesa |

## Avtorizacija in napake

Za `POST`, `PUT` in `DELETE` v glavo zahteve dodaj `Authorization: Bearer <zeton>`. Žeton JWT (HS256) izda storitev Uporabniki ob prijavi prek `POST /uporabniki/prijava`. Za spreminjanje kataloga mora imeti uporabnik vlogo `admin`.

| Status | Pomen |
|---|---|
| `400` | Neveljavni podatki, neveljaven ID ali neobstoječ žanr v `zanrIds` |
| `401` | Žeton manjka, je neveljaven ali je potekel |
| `403` | Uporabnik nima vloge `admin` |
| `404` | Film ali žanr s podanim ID-jem ne obstaja |
| `409` | Žanr s tem imenom že obstaja |
| `500` | Napaka strežnika |