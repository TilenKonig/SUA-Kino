import Fastify from 'fastify';
import swagger from '@fastify/swagger';
import swaggerUi from '@fastify/swagger-ui';
import { pool } from './db/pool';
import { obravnavaNapak, niNajdeno } from './napake';
import dvoraneRoutes from './routes/dvorane';
import projekcijeRoutes from './routes/projekcije';

export async function zgradiAplikacijo() {
  const app = Fastify({ logger: true });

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
  });

  return app;
}