using Worker.Download.Domain.Entities;

namespace Worker.Download.Infrastructure.RabbitMQ.ConexaoComRabbit;

public interface ITranscribePublisher
{
    Task PublishAsync(TranscribeJob job, CancellationToken cancellationToken = default);
}
