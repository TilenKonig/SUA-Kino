const express = require('express');
const { readFile } = require('node:fs/promises');
const { join } = require('node:path');
const db = require('./db/pool');

const { connectRabbitMQ } = require('./rabbitmq');
const logger = require('./middleware/logger');
const app = express();
const port = process.env.PORT || 3000;

app.use(logger);
app.use(express.json());

app.get('/openapi.json', (_req, res) => {
  res.sendFile(join(__dirname, 'openapi.json'));
});

app.get('/health', (_req, res) => res.json({ status: 'ok' }));

app.use('/filmi', require('./routes/filmi'));
app.use('/zanri', require('./routes/zanri'));

async function start() {

  const sql = await readFile(join(__dirname, 'db', 'create-tables.sql'), 'utf8');
  await db.query(sql);
  await connectRabbitMQ()

  app.listen(port, '0.0.0.0', () => {
    console.log(`Filmi poslušajo na vratih ${port}.`);
  });
}

start().catch(async (error) => {
  console.error('Zagon ni uspel:', error.message);
  process.exitCode = 1;
  await db.end();
});