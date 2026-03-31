using System.Text;
using Pipeline.Application.Common.Interfaces;
using RabbitMQ.Client;

namespace Pipeline.Infrastructure.Services;

/// <summary>
/// Publica mensagens em filas RabbitMQ.
/// Cada fila corresponde a um worker de pipeline.
/// </summary>
public class RabbitMqPublisher : IRabbitMqPublisher, IDisposable
{
    private readonly IConnection _connection;
    private readonly IModel _channel;

    public static class Queues
    {
        public const string Download = "pipeline.download";
        public const string Transcribe = "pipeline.transcribe";
        public const string Analyze = "pipeline.analyze";
        public const string Cut = "pipeline.cut";
        public const string LayoutApply = "pipeline.layout_apply";
        public const string GenerateCover = "pipeline.generate_cover";
        public const string Publish = "pipeline.publish";
    }

    public RabbitMqPublisher(string rabbitUrl)
    {
        var factory = new ConnectionFactory { Uri = new Uri(rabbitUrl) };
        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();

        // Declara todas as filas como duráveis
        foreach (var queue in new[]
        {
            Queues.Download, Queues.Transcribe, Queues.Analyze,
            Queues.Cut, Queues.LayoutApply, Queues.GenerateCover, Queues.Publish
        })
        {
            _channel.QueueDeclare(queue, durable: true, exclusive: false, autoDelete: false);
        }
    }

    public void Publish(string queue, string messageJson)
    {
        var body = Encoding.UTF8.GetBytes(messageJson);
        var props = _channel.CreateBasicProperties();
        props.Persistent = true;
        props.ContentType = "application/json";

        _channel.BasicPublish(exchange: "", routingKey: queue, basicProperties: props, body: body);
    }

    public Task PublishAsync(string queue, string messageJson)
    {
        Publish(queue, messageJson);
        return Task.CompletedTask;
    }

    public void PublishDelay(string queue, string messageJson, TimeSpan delay)
    {
        // Implementação simples via TTL + dead-letter; para produção usar plugin rabbitmq-delayed-message-exchange
        var delayQueue = $"{queue}.delay";
        var args = new Dictionary<string, object>
        {
            { "x-dead-letter-exchange", "" },
            { "x-dead-letter-routing-key", queue },
            { "x-message-ttl", (long)delay.TotalMilliseconds }
        };

        _channel.QueueDeclare(delayQueue, durable: true, exclusive: false, autoDelete: false, arguments: args);

        var body = Encoding.UTF8.GetBytes(messageJson);
        var props = _channel.CreateBasicProperties();
        props.Persistent = true;
        props.ContentType = "application/json";

        _channel.BasicPublish(exchange: "", routingKey: delayQueue, basicProperties: props, body: body);
    }

    public void Dispose()
    {
        _channel?.Close();
        _connection?.Close();
    }
}
