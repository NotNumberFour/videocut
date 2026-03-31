using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pipeline.Application.Auth.Commands;
using Pipeline.Application.Canais.Commands;
using Pipeline.Application.Canais.Queries;
using Pipeline.Application.Common.Interfaces;
using Pipeline.Application.ContasSociais.Commands;
using Pipeline.Application.ContasSociais.Queries;
using Pipeline.Application.Videos.Commands;
using Pipeline.Application.Videos.Queries;
using Pipeline.Application.Cortes.Commands;
using Pipeline.Application.Cortes.Queries;
using Pipeline.Application.Publicacoes.Queries;
using Pipeline.Application.Layout.Commands;
using Pipeline.Application.Layout.Queries;
using Pipeline.Infrastructure.Data;
using Pipeline.Infrastructure.Data.Repositories;
using Pipeline.Infrastructure.Services;

namespace Pipeline.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration config)
    {
        // EF Core + MySQL
        var connStr = config.GetConnectionString("DefaultConnection")
            ?? config["DATABASE_URL"]
            ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection não configurado.");

        services.AddDbContext<AppDbContext>(opt =>
            opt.UseMySql(connStr, ServerVersion.AutoDetect(connStr), mySql => mySql.EnableRetryOnFailure(3))
               .UseSnakeCaseNamingConvention());

        // Repositórios
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IContaSocialRepository, ContaSocialRepository>();
        services.AddScoped<ICanalMonitoradoRepository, CanalMonitoradoRepository>();
        services.AddScoped<IVideoFonteRepository, VideoFonteRepository>();
        services.AddScoped<ICorteVideoRepository, CorteVideoRepository>();
        services.AddScoped<IPublicacaoRepository, PublicacaoRepository>();
        services.AddScoped<ILayoutConfigRepository, LayoutConfigRepository>();
        services.AddScoped<ICapaConfigRepository, CapaConfigRepository>();

        // Serviços
        var jwtSecret = config["Jwt:Secret"] ?? config["JWT_SECRET"]
            ?? throw new InvalidOperationException("Jwt:Secret não configurado.");
        var jwtExpiry = config.GetValue<int?>("Jwt:ExpiryHours")
            ?? config.GetValue<int?>("JWT_EXPIRY_HOURS") ?? 24;
        services.AddSingleton<IJwtService>(new JwtService(jwtSecret, jwtExpiry));

        var sessionsPath = config["Storage:SessionsPath"]
            ?? config["SESSIONS_PATH"]
            ?? Path.Combine(AppContext.BaseDirectory, "sessions");
        services.AddSingleton<ISessionStatusService>(new SessionStatusService(sessionsPath));

        var workersPath = config["Storage:WorkersPath"]
            ?? Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "workers");
        var videosPath = config["Storage:VideosPath"]
            ?? config["VIDEOS_PATH"]
            ?? Path.Combine(AppContext.BaseDirectory, "videos");
        services.AddSingleton<IPythonWorkerService>(new PythonWorkerService(workersPath, videosPath));

        var rabbitUrl = config["RabbitMQ:Url"] ?? config["RABBITMQ_URL"] ?? "amqp://guest:guest@localhost:5672";
        services.AddSingleton<IRabbitMqPublisher>(new RabbitMqPublisher(rabbitUrl));

        // Handlers Application — Auth
        services.AddScoped<RegistrarUsuarioHandler>();
        services.AddScoped<LoginHandler>();

        // Handlers Application — Contas Sociais
        services.AddScoped<ConectarContaHandler>();
        services.AddScoped<DesconectarContaHandler>();
        services.AddScoped<ListarContasHandler>();
        services.AddScoped<GetStatusConexaoHandler>();

        // Handlers Application — Canais
        services.AddScoped<AdicionarCanalHandler>();
        services.AddScoped<ListarCanaisHandler>();

        // Handlers Application — Videos
        services.AddScoped<IniciarPipelineHandler>();
        services.AddScoped<ListarVideosHandler>();
        services.AddScoped<GetVideoHandler>();

        // Handlers Application — Cortes
        services.AddScoped<ListarCortesHandler>();
        services.AddScoped<AtualizarCorteHandler>();

        // Handlers Application — Publicações
        services.AddScoped<ListarPublicacoesHandler>();
        services.AddScoped<RetentarPublicacaoHandler>();

        // Handlers Application — Layout
        services.AddScoped<GetLayoutConfigHandler>();
        services.AddScoped<SalvarLayoutConfigHandler>();

        return services;
    }

    public static async Task MigrateAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();
    }
}
