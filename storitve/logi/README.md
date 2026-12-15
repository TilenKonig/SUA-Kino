## RabbitMQ in beleženje logov

Za centralizirano beleženje logov uporabljamo sporočilnega posrednika
RabbitMQ in mikrostoritev `logi`, ki omogoča prenos logov iz
sporočilne vrste v PostgreSQL bazo.

### Zagon

Za zagon celotnega projekta:

```bash
docker compose up -d --build
```

Za zagon samo mikrostoritve logi, RabbitMQ in PostgreSQL:

```bash
docker compose up -d --build logi
```

Če že imate obstoječi PostgreSQL volumen in baza `logi_db` še
ne obstaja, jo pred zagonom ustvarite z ukazoma:

```bash
docker compose up -d --wait postgres
docker compose exec postgres sh -c 'createdb -U "$POSTGRES_USER" logi_db'
```

Ob prvi inicializaciji PostgreSQL se baza samodejno ustvari
preko datoteke `init.sql`.

### RabbitMQ

Administracijski vmesnik je dostopen na:

http://localhost:15672

| Nastavitev | Vrednost |
|---|---|
| Username | kino |
| Password | kino |
| Exchange | kino.logs |
| Exchange type | fanout |
| Queue | kino.logs.queue |
| Routing key | Prazen niz |
| AMQP port | 5672 |
| Management port | 15672 |

### Povezava na RabbitMQ

Vsaka mikrostoritev ima v Docker Compose nastavljeno okoljsko
spremenljivko `RABBITMQ_URL`.

Znotraj Docker Compose:

```text
amqp://kino:kino@rabbitmq:5672
```

Pri lokalnem zagonu mikrostoritve:

```text
amqp://kino:kino@localhost:5672
```

### Format sporočil

Vsaka mikrostoritev mora pošiljati loge na Exchange `kino.logs`
v JSON formatu z naslednjo strukturo:

```json
{
    "timestamp": "2026-12-15T16:26:04.797Z",
    "logType": "INFO",
    "url": "http://localhost:3000/filmi",
    "correlationId": "123",
    "application": "filmi",
    "message": "Klic storitve GET filmi"
}
```

| Atribut | Opis |
|---|---|
| timestamp | Čas nastanka loga v ISO 8601 UTC formatu |
| logType | INFO, WARN ali ERROR |
| url | URL klicane storitve |
| correlationId | Identifikator povezane zahteve |
| application | Ime mikrostoritve |
| message | Opis dogodka |

Sporočila se pošiljajo kot `application/json`, s kodiranjem UTF-8
in nastavitvijo `persistent: true`.

Primer izpisa loga v konzoli:

```text
2026-12-15 16:26:04,797 INFO http://localhost:3000/filmi Correlation: 123 [filmi] - <* Klic storitve GET filmi *>
```

### Correlation ID

Za sledenje zahtevam med mikrostoritvami uporabljamo HTTP header:

```http
Correlation-ID: 123
```

Vsaka mikrostoritev mora:

- Preveriti, ali prejeta zahteva vsebuje `Correlation-ID`.
- Če obstaja, uporabiti obstoječi ID.
- Če ne obstaja, generirati nov UUID.
- Pri klicih drugih mikrostoritev posredovati isti ID.
- Vključiti Correlation ID v vse pripadajoče loge.

### Mikrostoritev logi

Osnovni URL: http://localhost:3005

| Metoda | Endpoint | Opis |
|---|---|---|
| POST | /logs | Prenese čakajoče loge iz RabbitMQ v bazo |
| GET | /logs/{datumOd}/{datumDo} | Vrne loge, prenesene v bazo med datumoma |
| DELETE | /logs | Izbriše vse loge iz baze |
| GET | /health | Preveri delovanje storitve |

#### Prenos logov v bazo

```http
POST http://localhost:3005/logs
```

Primer odgovora:

```json
{
    "preneseni": 5,
    "zavrnjeni": 0
}
```

#### Pridobivanje logov med datumoma

Datuma morata biti v formatu YYYY-MM-DD.

```http
GET http://localhost:3005/logs/2026-01-01/2026-12-31
```

Filtriranje se izvaja po času prenosa v bazo (`imported_at`).
Oba mejna datuma sta vključena.

#### Brisanje vseh logov

```http
DELETE http://localhost:3005/logs
```

Primer odgovora:

```json
{
    "izbrisani": 5
}
```

### Ročno testiranje RabbitMQ

1. Odprite http://localhost:15672.
2. Prijavite se z uporabniškim imenom `kino` in geslom `kino`.
3. Izberite Exchanges → kino.logs → Publish message.
4. Routing key pustite prazen.
5. V Payload vnesite JSON sporočilo po zgornjem primeru.
6. Kliknite Publish message.
7. Pod Queues and Streams preverite vrsto `kino.logs.queue`.
8. Izvedite POST /logs za prenos sporočil v bazo.
9. Izvedite GET /logs/{datumOd}/{datumDo} za pregled logov.

### Implementacija v posameznih mikrostoritvah

Vsak član ekipe mora v svojih mikrostoritvah implementirati:

- Povezavo na RabbitMQ preko `RABBITMQ_URL`.
- Beleženje INFO, WARN in ERROR dogodkov.
- Generiranje in posredovanje Correlation ID-ja.
- Pošiljanje strukturiranih JSON sporočil na Exchange `kino.logs`.
- Izpis logov v konzoli.

Priporočene knjižnice:

| Tehnologija | Knjižnica |
|---|---|
| Node.js / TypeScript | amqplib |
| Java / Spring Boot | spring-boot-starter-amqp |
| C# / .NET | RabbitMQ.Client |

Exchange, Queue in njuno povezavo samodejno ustvari mikrostoritev
`logi` ob zagonu.

### Projekcije in Vstopnice

Obe storitvi (Node/TS, Fastify) imata beleženje v `src/logiranje.ts`
(knjižnica `amqplib`).

- **Correlation ID**: Fastify ga vzame iz headerja `Correlation-ID`
  (`requestIdHeader`), sicer ustvari nov UUID. Na voljo je kot
  `request.id` in se vrne v headerju odgovora `Correlation-ID`.
- **Posredovanje**: klici na druge storitve (`Vstopnice → Projekcije`,
  `Vstopnice → Obvestila`, `Projekcije → Filmi`) pošljejo isti
  `Correlation-ID` in isti JWT (`glaveZaKlic(request)`).
- **Kaj se beleži**:
  - vsaka zahteva ob koncu: `Klic storitve POST /vstopnice - 201 (12 ms)`
    (2xx/3xx = INFO, 4xx = WARN, 5xx = ERROR),
  - klici drugih storitev: `Klic storitve Projekcije GET http://projekcije:3000/projekcije/6`,
  - poslovni dogodki: ustvarjena/posodobljena/izbrisana projekcija ali dvorana,
    nakup, skupinski nakup, zamenjava sedeža, unovčenje in brisanje vstopnice,
  - napake: nedosegljiva storitev (ERROR, 503), nepričakovana napaka (ERROR, 500),
    neobstoječ film/projekcija in neuspelo obvestilo (WARN).
- `/health`, `/docs` in `/openapi.json` se ne beležijo.
- Fastifyjev privzeti logger (pino) je izklopljen, da v konzoli ni
  podvojenih izpisov.
- **Izpad RabbitMQ**: storitev deluje naprej, logi se izpisujejo v konzolo
  in čakajo v pomnilniku (največ 1000). `amqplib` se sam ponovno poveže in
  čakajoči logi se takrat pošljejo. Brez `RABBITMQ_URL` storitev logira samo
  v konzolo.
- Dogodki brez HTTP zahteve (zagon, povezava z RabbitMQ) gredo samo v konzolo,
  z `-` namesto URL-ja in Correlation ID-ja.

Primer sledenja enemu nakupu (`Correlation-ID: test-nakup-123`):

```text
INFO vstopnice  http://localhost:5004/vstopnice        - Klic storitve Projekcije GET http://projekcije:3000/projekcije/6
INFO projekcije http://projekcije:3000/projekcije/6    - Klic storitve GET /projekcije/6 - 200 (5 ms)
INFO vstopnice  http://localhost:5004/vstopnice        - Kupljena vstopnica 1 (projekcija 6, vrsta 2, sedež 3, uporabnik 1)
INFO vstopnice  http://localhost:5004/vstopnice        - Klic storitve Obvestila POST http://obvestila:8080/obvestila (uporabnik 1)
INFO vstopnice  http://localhost:5004/vstopnice        - Klic storitve POST /vstopnice - 201 (48 ms)
```

Preizkus:

```bash
curl -X POST http://localhost:5004/vstopnice \
  -H "Authorization: Bearer <zeton>" -H "Content-Type: application/json" \
  -H "Correlation-ID: test-nakup-123" \
  -d '{"projekcijaId": 6, "vrsta": 2, "sedez": 3}'
curl -X POST http://localhost:3005/logs
curl http://localhost:3005/logs/2026-12-15/2026-12-15
```
