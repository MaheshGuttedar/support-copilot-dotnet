using Confluent.Kafka;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<IProducer<string, string>>(_ =>
    new ProducerBuilder<string, string>(new ProducerConfig
    {
        BootstrapServers = builder.Configuration["Kafka:Bootstrap"] ?? "localhost:9092",
        EnableIdempotence = true
    }).Build());

var app = builder.Build();

app.MapPost("/tickets", async (Ticket ticket, IProducer<string, string> producer) =>
{
    var id = Guid.NewGuid().ToString();
    await producer.ProduceAsync("tickets", new Message<string, string>
    {
        Key = id,
        Value = System.Text.Json.JsonSerializer.Serialize(ticket)
    });
    return Results.Accepted($"/tickets/{id}", new { id });
});

app.Run();

record Ticket(string Customer, string Subject, string Body);
