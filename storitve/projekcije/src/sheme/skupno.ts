export const napaka = {
  type: 'object',
  properties: { napaka: { type: 'string' }, sporocilo: { type: 'string' } },
  required: ['napaka', 'sporocilo'],
};

export const idParam = {
  type: 'object',
  properties: { id: { type: 'integer', minimum: 1 } },
  required: ['id'],
};