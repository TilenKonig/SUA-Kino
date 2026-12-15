import { randomUUID } from 'node:crypto';
import Fastify, { type FastifyRequest } from 'fastify';
import swagger from '@fastify/swagger';
import swaggerUi from '@fastify/swagger-ui';
import { pool } from './db/pool';
import { obravnavaNapak, niNajdeno } from './napake';
import { zapisiLog, zapriRabbitMQ } from './logiranje';
import dvoraneRoutes from './routes/dvorane';
import projekcijeRoutes from './routes/projekcije';

// Poti, ki jih ne beležimo (health check, Swagger).
function sistemskaPot(request: FastifyRequest) {
  const pot = request.url.split('?')[0];
  return pot === '/health' || pot === '/openapi.json' || pot.startsWith('/docs');
}

export async function zgradiAplikacijo() {
  const app = Fastify({
    // Logiramo sami (logiranje.ts), v formatu, ki ga pričakuje storitev logi.
    logger: false,
    // request.id = Correlation ID: prevzamemo prejetega, sicer ustvarimo novega.
    requestIdHeader: 'correlation-id',
    genReqId: () => randomUUID(),
  });

  app.addHook('onRequest', async (request, reply) => {
    reply.header('Correlation-ID', request.id);
  });

  app.addHook('onResponse', async (request, reply) => {
    if (sistemskaPot(request)) return;
    const status = reply.statusCode;
    const tip = status >= 500 ? 'ERROR' : status >= 400 ? 'WARN' : 'INFO';
    const pot = request.url.split('?')[0];
    zapisiLog(request, tip, `Klic storitve ${request.method} ${pot} - ${status} (${Math.round(reply.elapsedTime)} ms)`);
  });

  await app.register(swagger, {
    openapi: {
      openapi: '3.0.3',
      info: { title: 'Projekcije', description: 'Dvorane in projekcije kina', version: '1.0.0' },
      servers: [{ url: 'http://localhost:5003' }],
      components: {
        securitySchemes: {
          bearerAuth: { type: 'http', scheme: 'bearer', bearerFormat: 'JWT' },
        },
      },
    },
  });
  await app.register(swaggerUi, { routePrefix: '/docs' });

  app.setErrorHandler(obravnavaNapak);
  app.setNotFoundHandler(niNajdeno);

  app.get('/health', { schema: { tags: ['Sistem'] } }, async () => ({ status: 'ok' }));
  app.get('/openapi.json', { schema: { hide: true } }, async () => app.swagger());

  await app.register(dvoraneRoutes);
  await app.register(projekcijeRoutes);

  app.addHook('onClose', async () => {
    await pool.end();
    await zapriRabbitMQ();
  });

  return app;
}