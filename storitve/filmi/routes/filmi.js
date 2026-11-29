const express = require('express');
const filmi = require('../controllers/filmi');
const preveriJwt = require('../middleware/preveriJwt');

const router = express.Router();

router.get('/', filmi.pridobiFilme);
router.get('/:id', filmi.pridobiFilm);
router.post('/', preveriJwt, filmi.dodajFilm);
router.put('/:id', preveriJwt, filmi.posodobiFilm);
router.delete('/:id', preveriJwt, filmi.izbrisiFilm);

module.exports = router;