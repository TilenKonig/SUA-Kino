const express = require('express');
const zanri = require('../controllers/zanri');
const preveriJwt = require('../middleware/preveriJwt');

const router = express.Router();

router.get('/', zanri.pridobiZanre);
router.post('/', preveriJwt, zanri.dodajZanr);
router.put('/:id', preveriJwt, zanri.posodobiZanr);
router.delete('/:id', preveriJwt, zanri.izbrisiZanr);

module.exports = router;