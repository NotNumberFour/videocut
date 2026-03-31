using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Worker.Download.Domain.Entities;
using Worker.Download.Infrastructure.RabbitMQ.ConexaoComRabbit;

namespace Worker.Download.Presentation.Worker;

public class DownloadWorker : BackgroundService
{
    private readonly IRabbitMqConnection _rabbitMqConnection;
    private readonly ITranscribePublisher _transcribePublisher;
    private global::RabbitMQ.Client.IModel? _channel;

    public DownloadWorker(IRabbitMqConnection rabbitMqConnection, ITranscribePublisher transcribePublisher)
    {
        _rabbitMqConnection = rabbitMqConnection;
        _transcribePublisher = transcribePublisher;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _channel = _rabbitMqConnection.CreateModel();
        _channel.QueueDeclare(queue: "pipeline.download", durable: true, exclusive: false, autoDelete: false, arguments: null);
        _channel.QueueDeclare(queue: "pipeline.transcribe", durable: true, exclusive: false, autoDelete: false, arguments: null);

        var consumer = new EventingBasicConsumer(_channel);

        consumer.Received += async (_, eventArgs) =>
        {
            var body = eventArgs.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);

            try
            {
                var downloadJob = JsonSerializer.Deserialize<DownloadJob>(message);
                if (downloadJob is null)
                {
                    channel.BasicNack(eventArgs.DeliveryTag, false, false);
                    return;
                }

                var transcribeJob = new TranscribeJob
                {
                    Id = Guid.NewGuid(),
                    DownloadJobId = downloadJob.Id,
                    FilePath = downloadJob.OutputPath,
                    CreatedAt = DateTime.UtcNow
                };

                await _transcribePublisher.PublishAsync(transcribeJob, stoppingToken);
                channel.BasicAck(eventArgs.DeliveryTag, false);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Falha em processamento: {ex.Message}");
                channel.BasicNack(eventArgs.DeliveryTag, false, true);
            }
        };

        _channel?.BasicConsume(queue: "pipeline.download", autoAck: false, consumer: consumer);

        Console.WriteLine("Worker.Download iniciado e escutando pipeline.download...");

        return Task.Delay(Timeout.Infinite, stoppingToken);
    }

    public override Task StopAsync(CancellationToken cancellationToken)
    {
        _channel?.Close();
        _channel?.Dispose();
        return base.StopAsync(cancellationToken);
    }
}
