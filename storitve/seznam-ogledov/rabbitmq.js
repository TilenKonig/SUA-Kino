const amqp = require('amqplib');

let channel;

async function connectRabbitMQ() {
    try {
        const connection = await amqp.connect(process.env.RABBITMQ_URL);

        channel = await connection.createChannel();

        console.log('RabbitMQ povezan');
    } catch (error) {
        console.error('Napaka pri povezovanju na RabbitMQ:', error.message);
    }
}

function sendLog(log) {
    if (!channel) return;

    channel.publish(
        'kino.logs',
        '',
        Buffer.from(JSON.stringify(log)),
        {
            persistent: true,
            contentType: 'application/json'
        }
    );
}

module.exports = { connectRabbitMQ, sendLog };