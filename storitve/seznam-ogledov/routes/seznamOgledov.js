const express = require('express');
const seznamOgledov = require('../controllers/seznamOgledov');
const preveriJwt = require('../middleware/preveriJwt');

const router = express.Router();

router.use(preveriJwt);

router.get('/', seznamOgledov.pridobiSeznam);
router.get('/:id', seznamOgledov.pridobiVnos);
router.post('/', seznamOgledov.dodajVnos);
router.put('/:id', seznamOgledov.posodobiVnos);
router.delete('/:id', seznamOgledov.izbrisiVnos);
router.delete('/', seznamOgledov.izprazniSeznam);

module.exports = router;