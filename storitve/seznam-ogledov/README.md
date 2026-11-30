# Seznam ogledov

## Zagon

V korenu repozitorija zaženi:

```cmd
docker compose up --build -d filmi seznam-ogledov
```

Seznam ogledov je dostopen na `http://localhost:3001`. Docker Compose storitvi poda `DATABASE_URL`, `JWT_SECRET` in `MOVIES_URL`. Ob zagonu storitev ustvari manjkajočo tabelo.

Storitev pri dodajanju ali zamenjavi filma preveri njegov obstoj prek `GET /filmi/{filmId}`.

## Endpointi

| Metoda | Pot | Dostop | Parametri ali telo zahteve | Uspešen odgovor |
|---|---|---|---|---|
| GET | `/health` | Javno | — | `200` – `{"status":"ok"}` |
| GET | `/openapi.json` | Javno | — | `200` – dokumentacija OpenAPI |
| GET | `/seznam-ogledov` | Prijavljen uporabnik | Neobvezen parameter `userId` | `200` – seznam vnosov |
| GET | `/seznam-ogledov/{id}` | Lastnik vnosa | `id` v poti | `200` – posamezen vnos |
| POST | `/seznam-ogledov` | Prijavljen uporabnik | JSON s poljem `filmId` | `201` – ustvarjen vnos |
| PUT | `/seznam-ogledov/{id}` | Lastnik vnosa | `id` v poti in JSON s poljem `filmId` | `200` – posodobljen vnos |
| DELETE | `/seznam-ogledov/{id}` | Lastnik vnosa | `id` v poti | `204` – brez telesa |
| DELETE | `/seznam-ogledov` | Prijavljen uporabnik | — | `204` – izbriše vse vnose s svojega seznama |

`id` je ID vnosa na seznamu, `filmId` pa ID filma v katalogu. Če pri branju seznama podaš `?userId=`, se mora ujemati z ID-jem uporabnika iz žetona.

## Avtorizacija in napake

Pri vseh zahtevah za `/seznam-ogledov` dodaj glavo `Authorization: Bearer <zeton>`. Žeton JWT izda storitev Uporabniki ob prijavi prek `POST /uporabniki/prijava`.

| Status | Pomen |
|---|---|
| `400` | Neveljaven ID ali neveljavno telo zahteve |
| `401` | Žeton manjka, je neveljaven ali je potekel |
| `403` | Podani `userId` se ne ujema z uporabnikom iz žetona |
| `404` | Vnos na seznamu prijavljenega uporabnika ne obstaja |
| `409` | Film je že na uporabnikovem seznamu |
| `422` | Film s podanim `filmId` ne obstaja |
| `500` | Napaka strežnika |
| `503` | Obstoja filma trenutno ni mogoče preveriti |