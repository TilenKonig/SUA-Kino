import 'fastify';

export interface UporabnikZeton {
  sub: string;
  name?: string;
  vloga: string;
  iat: number;
  exp: number;
}

declare module 'fastify' {
  interface FastifyRequest {
    uporabnik?: UporabnikZeton;
  }
}