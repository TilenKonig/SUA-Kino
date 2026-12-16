const {randomUUID} = require("crypto");
const {sendLog} = require("../rabbitmq");

function logger(req, res, next) {
    const correlationId = req.get("Correlation-ID") || randomUUID();

    req.correlationId = correlationId;
    res.setHeader("Correlation-ID", correlationId);

    res.on("finish", () => {
        let logType = "INFO";

        if (res.statusCode >= 500) {
            logType = "ERROR";
        } else if (res.statusCode >= 400) {
            logType = "WARN";
        }

        const path = req.originalUrl.split("?")[0];

        const log = {
            timestamp: new Date().toISOString(),
            logType: logType,
            url: `${req.protocol}://${req.get("host")}${path}`,
            correlationId: correlationId,
            application: "seznam-ogledov",
            message: `Klic storitve ${req.method} ${path} - ${res.statusCode}`,
        };

        const time = log.timestamp
            .replace("T", " ")
            .replace(".", ",")
            .replace("Z", "");

        console.log(
            `${time} ${log.logType} ${log.url} Correlation: ${log.correlationId} [seznam-ogledov] - <* ${log.message} *>`,
        );

        sendLog(log);
    });

    next();
}

module.exports = logger;
