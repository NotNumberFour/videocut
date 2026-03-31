using RabbitMQ.Client;

namespace Worker.Download.Infrastructure.RabbitMQ.ConexaoComRabbit;

public interface IRabbitMqConnection
{
    global::RabbitMQ.Client.IModel CreateModel();
    global::RabbitMQ.Client.IConnection GetConnection();
}
