using System; using RabbitMQ.Client; var factory = new ConnectionFactory { HostName = "localhost" }; Console.WriteLine(factory.GetType());
