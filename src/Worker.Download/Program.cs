using Worker.Download.Infrastructure.RabbitMQ.ConexaoComRabbit;
using Worker.Download.Presentation.Worker;

var builder = Host.CreateDefaultBuilder(args);

builder.ConfigureServices((hostContext, services) =>
{
    services.AddSingleton<IRabbitMqConnection, RabbitMqConnection>();
    services.AddSingleton<ITranscribePublisher, TranscribePublisher>();
    services.AddHostedService<DownloadWorker>();
});

await builder.Build().RunAsync();
