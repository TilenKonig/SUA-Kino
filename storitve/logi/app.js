const express = require("express");
const amqp = require("amqplib");
const {Pool} = require("pg");

const app = express();

const db = new Pool({
    connectionString: process.env.DATABASE_URL,
});

const exchange = "kino.logs";
const queue = "kino.logs.queue";

let channel;

async function createTable() {
    await db.query(`
        CREATE TABLE IF NOT EXISTS logs (
            id SERIAL PRIMARY KEY,
            timestamp TIMESTAMPTZ NOT NULL,
            log_type TEXT NOT NULL,
            url TEXT NOT NULL,
            correlation_id TEXT NOT NULL,
            application TEXT NOT NULL,
            message TEXT NOT NULL,
            imported_at TIMESTAMPTZ DEFAULT NOW()
        )
    `);

    console.log("Tabela logs je pripravljena");
}

async function connectRabbitMQ() {
    const connection = await amqp.connect(process.env.RABBITMQ_URL);

    channel = await connection.createChannel();

    await channel.assertExchange(exchange, "fanout", {
        durable: true,
    });

    await channel.assertQueue(queue, {
        durable: true,
    });

    await channel.bindQueue(queue, exchange, "");

    connection.on("close", () => process.exit(1));

    console.log("RabbitMQ je pripravljen");
}

app.get("/health", (req, res) => {
    res.sendStatus(200);
});

app.post("/logs", async (req, res) => {
    let count = 0;
    let rejected = 0;

    const info = await channel.checkQueue(queue);

    for (let i = 0; i < info.messageCount; i++) {
        const msg = await channel.get(queue, {
            noAck: false,
        });

        if (!msg) break;

        let log;

        try {
            log = JSON.parse(msg.content.toString());

            if (
                !log.timestamp ||
                isNaN(Date.parse(log.timestamp)) ||
                !["INFO", "WARN", "ERROR"].includes(log.logType) ||
                !log.url ||
                !log.correlationId ||
                !log.application ||
                !log.message
            ) {
                throw new Error("Neveljaven log");
            }
        } catch (error) {
            channel.reject(msg, false);
            rejected++;
            continue;
        }

        try {
            await db.query(
                `
                INSERT INTO logs (
                    timestamp,
                    log_type,
                    url,
                    correlation_id,
                    application,
                    message
                )
                VALUES ($1, $2, $3, $4, $5, $6)
            `,
                [
                    log.timestamp,
                    log.logType,
                    log.url,
                    log.correlationId,
                    log.application,
                    log.message,
                ],
            );

            channel.ack(msg);
            count++;
        } catch (error) {
            channel.nack(msg, false, true);

            console.error(error);

            return res.status(500).json({
                error: "Napaka pri shranjevanju logov",
            });
        }
    }

    res.json({
        preneseni: count,
        zavrnjeni: rejected,
    });
});


app.get("/logs/:datumOd/:datumDo", async (req, res) => {
    const {datumOd, datumDo} = req.params;

    const result = await db.query(
        `
        SELECT * FROM logs
        WHERE imported_at >= $1::date
        AND imported_at < $2::date + INTERVAL '1 day'
        ORDER BY imported_at DESC
    `,
        [datumOd, datumDo],
    );

    res.json(result.rows);
});


app.delete("/logs", async (req, res) => {
    const result = await db.query("DELETE FROM logs");

    res.json({
        izbrisani: result.rowCount,
    });
});


app.use((error, req, res, next) => {
    console.error(error);

    res.status(500).json({
        error: "Napaka na strezniku",
    });
});


async function start() {
    await createTable();
    await connectRabbitMQ();

    app.listen(3000, () => {
        console.log("Storitev logi deluje na portu 3000");
    });
}

start().catch((error) => {
    console.error(error);
    process.exit(1);
});
