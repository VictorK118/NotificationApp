using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

var factory = new ConnectionFactory
{
    HostName = "rabbitmq"
};

using var connection = factory.CreateConnection();
using var channel = connection.CreateModel();

channel.ExchangeDeclare("notifications", ExchangeType.Fanout);

var queueName = channel.QueueDeclare().QueueName;
channel.QueueBind(queueName, "notifications", "");

var consumer = new EventingBasicConsumer(channel);
consumer.Received += (_, ea) =>
{
    var message = Encoding.UTF8.GetString(ea.Body.ToArray());
    Console.WriteLine($"[EmailWorker] Sending email: {message}");
};

channel.BasicConsume(queueName, true, consumer);

Console.WriteLine("EmailWorker started");
Thread.Sleep(Timeout.Infinite);