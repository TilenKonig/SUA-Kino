import { napaka, idParam } from './skupno';
import { dvorana } from './dvorane';

const projekcija = {
  type: 'object',
  properties: {
    id: { type: 'integer' },
    filmId: { type: 'integer' },
    filmNaslov: { type: 'string' },
    dvoranaId: { type: 'integer' },
    zacetek: { type: 'string', format: 'date-time' },
    konec: { type: 'string', format: 'date-time' },
    cena: { type: 'number' },
    dvorana,
  },
  required: ['id', 'filmId', 'filmNaslov', 'dvoranaId', 'zacetek', 'konec', 'cena', 'dvorana'],
};

const vnosProjekcije = {
  type: 'object',
  properties: {
    filmId: { type: 'integer', minimum: 1 },
    filmNaslov: { type: 'string', minLength: 1, maxLength: 200 },
    trajanjeMinut: { type: 'integer', minimum: 1, maximum: 600 },
    dvoranaId: { type: 'integer', minimum: 1 },
    zacetek: { type: 'string', format: 'date-time', description: 'ISO 8601 z časovnim pasom, npr. 2026-12-05T18:00:00Z' },
    cena: { type: 'number', minimum: 0, maximum: 100 },
  },
  required: ['filmId', 'filmNaslov', 'trajanjeMinut', 'dvoranaId', 'zacetek', 'cena'],
  additionalProperties: false,
};

const filtri = {
  type: 'object',
  properties: {
    filmId: { type: 'integer', minimum: 1 },
    dvoranaId: { type: 'integer', minimum: 1 },
  },
};

const skupno = { tags: ['Projekcije'], security: [{ bearerAuth: [] }] };

export const seznamProjekcij = {
  ...skupno,
  summary: 'Seznam projekcij (neobvezno filtrirano po filmu ali dvorani)',
  querystring: filtri,
  response: { 200: { type: 'array', items: projekcija }, 400: napaka, 401: napaka },
};

export const enaProjekcija = {
  ...skupno,
  summary: 'Ena projekcija po id (uporabljajo jo Vstopnice)',
  params: idParam,
  response: { 200: projekcija, 400: napaka, 401: napaka, 404: napaka },
};

export const ustvariProjekcijo = {
  ...skupno,
  summary: 'Ustvari projekcijo (admin)',
  body: vnosProjekcije,
  response: { 201: projekcija, 400: napaka, 401: napaka, 403: napaka, 404: napaka, 409: napaka },
};

export const posodobiProjekcijo = {
  ...skupno,
  summary: 'Posodobi projekcijo (admin)',
  params: idParam,
  body: vnosProjekcije,
  response: { 200: projekcija, 400: napaka, 401: napaka, 403: napaka, 404: napaka, 409: napaka },
};

export const izbrisiProjekcijo = {
  ...skupno,
  summary: 'Izbriši projekcijo (admin)',
  params: idParam,
  response: {
    204: { description: 'Projekcija izbrisana', type: 'null' },
    400: napaka, 401: napaka, 403: napaka, 404: napaka,
  },
};