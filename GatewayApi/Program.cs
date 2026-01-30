using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var instanceName = Environment.GetEnvironmentVariable("INSTANCE_NAME") ?? "unknown";

var factory = new ConnectionFactory
{
    HostName = "rabbitmq"
};

var connection = factory.CreateConnection();
var channel = connection.CreateModel();

channel.ExchangeDeclare(
    exchange: "notifications",
    type: ExchangeType.Fanout
);

app.MapPost("/notify", async (HttpContext context) =>
{
    var payload = new
    {
        Message = "User registered",
        Instance = instanceName,
        Timestamp = DateTime.UtcNow
    };

    var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(payload));

    channel.BasicPublish(
        exchange: "notifications",
        routingKey: "",
        basicProperties: null,
        body: body
    );

    Console.WriteLine($"[API {instanceName}] Published notification");

    await context.Response.WriteAsync($"Handled by {instanceName}");
});

app.UseDefaultFiles();
app.UseStaticFiles();

app.Run();