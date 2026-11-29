const napaka = {
  type: 'object',
  properties: { napaka: { type: 'string' }, sporocilo: { type: 'string' } },
  required: ['napaka', 'sporocilo'],
};

const dvorana = {
  type: 'object',
  properties: {
    id: { type: 'integer' },
    ime: { type: 'string' },
    vrste: { type: 'integer' },
    sedezevVVrsti: { type: 'integer' },
  },
  required: ['id', 'ime', 'vrste', 'sedezevVVrsti'],
};

const vnosDvorane = {
  type: 'object',
  properties: {
    ime: { type: 'string', minLength: 1, maxLength: 100 },
    vrste: { type: 'integer', minimum: 1, maximum: 100 },
    sedezevVVrsti: { type: 'integer', minimum: 1, maximum: 100 },
  },
  required: ['ime', 'vrste', 'sedezevVVrsti'],
  additionalProperties: false,
};

const idParam = {
  type: 'object',
  properties: { id: { type: 'integer', minimum: 1 } },
  required: ['id'],
};

const skupno = { tags: ['Dvorane'], security: [{ bearerAuth: [] }] };

export const seznamDvoran = {
  ...skupno,
  summary: 'Seznam vseh dvoran',
  response: { 200: { type: 'array', items: dvorana }, 401: napaka },
};

export const enaDvorana = {
  ...skupno,
  summary: 'Ena dvorana po id',
  params: idParam,
  response: { 200: dvorana, 400: napaka, 401: napaka, 404: napaka },
};

export const ustvariDvorano = {
  ...skupno,
  summary: 'Ustvari dvorano (admin)',
  body: vnosDvorane,
  response: { 201: dvorana, 400: napaka, 401: napaka, 403: napaka, 409: napaka },
};

export const posodobiDvorano = {
  ...skupno,
  summary: 'Posodobi dvorano (admin)',
  params: idParam,
  body: vnosDvorane,
  response: { 200: dvorana, 400: napaka, 401: napaka, 403: napaka, 404: napaka, 409: napaka },
};

export const izbrisiDvorano = {
  ...skupno,
  summary: 'Izbriši dvorano (admin)',
  params: idParam,
  response: {
    204: { description: 'Dvorana izbrisana', type: 'null' },
    400: napaka, 401: napaka, 403: napaka, 404: napaka, 409: napaka,
  },
};