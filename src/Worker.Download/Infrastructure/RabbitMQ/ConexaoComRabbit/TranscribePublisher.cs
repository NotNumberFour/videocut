using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using Worker.Download.Domain.Entities;

namespace Worker.Download.Infrastructure.RabbitMQ.ConexaoComRabbit;

public class TranscribePublisher : ITranscribePublisher
{
    private readonly IRabbitMqConnection _rabbitMqConnection;

    public TranscribePublisher(IRabbitMqConnection rabbitMqConnection)
    {
        _rabbitMqConnection = rabbitMqConnection;
    }

    public Task PublishAsync(TranscribeJob job, CancellationToken cancellationToken = default)
    {
        using var channel = _rabbitMqConnection.CreateModel();

        channel.QueueDeclare(queue: "pipeline.transcribe", durable: true, exclusive: false, autoDelete: false, arguments: null);

        var json = JsonSerializer.Serialize(job);
        var body = Encoding.UTF8.GetBytes(json);

        var properties = channel.CreateBasicProperties();
        properties.Persistent = true;

        channel.BasicPublish(exchange: string.Empty, routingKey: "pipeline.transcribe", basicProperties: properties, body: body);

        Console.WriteLine($"Enviado para pipeline.transcribe: {job.Id}");

        return Task.CompletedTask;
    }
}
