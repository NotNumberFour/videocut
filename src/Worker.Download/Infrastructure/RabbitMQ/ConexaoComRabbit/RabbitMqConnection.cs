using RabbitMQ.Client;

namespace Worker.Download.Infrastructure.RabbitMQ.ConexaoComRabbit;

public class RabbitMqConnection : IRabbitMqConnection, IDisposable
{
    private readonly IConnection _connection;

    public RabbitMqConnection()
    {
        var rabbitUrl = Environment.GetEnvironmentVariable("RABBITMQ_URL") ?? "amqp://guest:guest@localhost:5672";
        var uri = new Uri(rabbitUrl);

        var factory = new ConnectionFactory
        {
            Uri = uri,
            DispatchConsumersAsync = true
        };

        _connection = factory.CreateConnection();
    }

    public global::RabbitMQ.Client.IModel CreateModel() => _connection.CreateModel();

    public global::RabbitMQ.Client.IConnection GetConnection() => _connection;

    public void Dispose()
    {
        if (_connection.IsOpen)
            _connection.Close();

        _connection.Dispose();
    }
}
