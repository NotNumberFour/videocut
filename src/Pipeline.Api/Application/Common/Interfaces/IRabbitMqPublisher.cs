namespace Pipeline.Application.Common.Interfaces;

public interface IRabbitMqPublisher
{
    void Publish(string queue, string messageJson);
    Task PublishAsync(string queue, string messageJson);
    void PublishDelay(string queue, string messageJson, TimeSpan delay);
}
