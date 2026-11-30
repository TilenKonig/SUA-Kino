import { napaka, idParam } from './skupno';

const vstopnica = {
  type: 'object',
  properties: {
    id: { type: 'integer' },
    uporabnikId: { type: 'integer' },
    projekcijaId: { type: 'integer' },
    vrsta: { type: 'integer' },
    sedez: { type: 'integer' },
    cena: { type: 'number' },
    unovcena: { type: 'boolean' },
    ustvarjeno: { type: 'string', format: 'date-time' },
  },
  required: ['id', 'uporabnikId', 'projekcijaId', 'vrsta', 'sedez', 'cena', 'unovcena', 'ustvarjeno'],
};

const vrstaInSedez = {
  vrsta: { type: 'integer', minimum: 1, maximum: 100 },
  sedez: { type: 'integer', minimum: 1, maximum: 100 },
};

const sedezVnos = {
  type: 'object',
  properties: vrstaInSedez,
  required: ['vrsta', 'sedez'],
  additionalProperties: false,
};

const projekcijaParam = {
  type: 'object',
  properties: { projekcijaId: { type: 'integer', minimum: 1 } },
  required: ['projekcijaId'],
};

// uporabnikId je neobvezen; če je poslan, se mora ujemati s sub, sicer 403
const uporabnikIdPolje = { type: 'integer', minimum: 1, description: 'Neobvezno, mora biti enak sub iz žetona' };

const skupno = { tags: ['Vstopnice'], security: [{ bearerAuth: [] }] };

export const mojeVstopnice = {
  ...skupno,
  summary: 'Vstopnice prijavljenega uporabnika',
  querystring: { type: 'object', properties: { uporabnikId: uporabnikIdPolje } },
  response: { 200: { type: 'array', items: vstopnica }, 400: napaka, 401: napaka, 403: napaka },
};

export const enaVstopnica = {
  ...skupno,
  summary: 'Ena vstopnica (lastnik ali admin)',
  params: idParam,
  response: { 200: vstopnica, 400: napaka, 401: napaka, 403: napaka, 404: napaka },
};

export const zasedeniSedezi = {
  ...skupno,
  summary: 'Zasedeni sedeži projekcije',
  params: projekcijaParam,
  response: {
    200: {
      type: 'object',
      properties: {
        projekcijaId: { type: 'integer' },
        zasedeni: { type: 'array', items: { type: 'object', properties: vrstaInSedez } },
      },
    },
    400: napaka, 401: napaka,
  },
};

export const nakup = {
  ...skupno,
  summary: 'Nakup vstopnice za en sedež (plačilo je simulirano)',
  body: {
    type: 'object',
    properties: { projekcijaId: { type: 'integer', minimum: 1 }, ...vrstaInSedez, uporabnikId: uporabnikIdPolje },
    required: ['projekcijaId', 'vrsta', 'sedez'],
    additionalProperties: false,
  },
  response: { 201: vstopnica, 400: napaka, 401: napaka, 403: napaka, 404: napaka, 409: napaka },
};

export const skupinskiNakup = {
  ...skupno,
  summary: 'Nakup več sedežev naenkrat (vse ali nič)',
  body: {
    type: 'object',
    properties: {
      projekcijaId: { type: 'integer', minimum: 1 },
      sedezi: { type: 'array', items: sedezVnos, minItems: 1, maxItems: 10 },
      uporabnikId: uporabnikIdPolje,
    },
    required: ['projekcijaId', 'sedezi'],
    additionalProperties: false,
  },
  response: { 201: { type: 'array', items: vstopnica }, 400: napaka, 401: napaka, 403: napaka, 404: napaka, 409: napaka },
};

export const zamenjavaSedeza = {
  ...skupno,
  summary: 'Zamenjava sedeža pred začetkom projekcije (lastnik ali admin)',
  params: idParam,
  body: sedezVnos,
  response: { 200: vstopnica, 400: napaka, 401: napaka, 403: napaka, 404: napaka, 409: napaka },
};

export const unovcenje = {
  ...skupno,
  summary: 'Označi vstopnico kot unovčeno ob vhodu (admin)',
  params: idParam,
  response: { 200: vstopnica, 400: napaka, 401: napaka, 403: napaka, 404: napaka, 409: napaka },
};

export const izbrisVstopnice = {
  ...skupno,
  summary: 'Izbriši vstopnico (admin)',
  params: idParam,
  response: { 204: { description: 'Vstopnica izbrisana', type: 'null' }, 400: napaka, 401: napaka, 403: napaka, 404: napaka },
};

export const izbrisVstopnicProjekcije = {
  ...skupno,
  summary: 'Izbriši vse vstopnice projekcije (admin)',
  params: projekcijaParam,
  response: { 204: { description: 'Vstopnice izbrisane', type: 'null' }, 400: napaka, 401: napaka, 403: napaka },
};