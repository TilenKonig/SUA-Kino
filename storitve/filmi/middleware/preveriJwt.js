const jwt = require("jsonwebtoken");

function preveriJwt(req, res, next) {
    const glava = req.get("Authorization") ?? "";
    const ujemanje = /^Bearer\s+(\S+)$/i.exec(glava);

    if (!ujemanje) {
        return res.status(401).json({napaka: "Manjka dostopni žeton."});
    }

    const skrivnost = process.env.JWT_SECRET;

    if (!skrivnost || skrivnost.length < 32) {
        return res
            .status(500)
            .json({napaka: "Preverjanje žetonov ni nastavljeno."});
    }

    try {
        const uporabnik = jwt.verify(ujemanje[1], skrivnost, {
            algorithms: ["HS256"],
        });

        if (!uporabnik.sub || typeof uporabnik.exp !== "number") {
            return res.status(401).json({napaka: "Neveljaven dostopni žeton."});
        }

        if (uporabnik.vloga !== "admin") {
            return res.status(403).json({
                napaka: "To dejanje lahko izvede samo skrbnik.",
            });
        }
        
        req.uporabnik = uporabnik;
        return next();
    } catch {
        return res
            .status(401)
            .json({napaka: "Neveljaven ali potekel dostopni žeton."});
    }
}

module.exports = preveriJwt;
