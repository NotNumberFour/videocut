using System.Text.Json;
using Pipeline.Application.Common.Interfaces;
using Pipeline.Domain.Entities;
using Pipeline.Domain.Enums;
using Pipeline.Infrastructure.Services;

namespace Pipeline.Application.Videos.Commands;

public record IniciarPipelineCommand(
    Guid UsuarioId,
    string YoutubeUrl,
    string[] Plataformas
);

public record IniciarPipelineResult(
    Guid VideoId,
    string Status,
    string Mensagem
);

public class IniciarPipelineHandler(
    ICanalMonitoradoRepository canaisRepo,
    IVideoFonteRepository videosRepo,
    IRabbitMqPublisher publisher)
{
    public async Task<IniciarPipelineResult> Handle(IniciarPipelineCommand cmd)
    {
        // Extrai youtubeVideoId da URL
        var youtubeVideoId = ExtrairVideoId(cmd.YoutubeUrl);
        if (string.IsNullOrEmpty(youtubeVideoId))
            throw new Domain.Exceptions.ValidationException("URL do YouTube inválida.");

        // Verifica se já existe
        var existente = await videosRepo.GetByYoutubeIdAsync(youtubeVideoId);
        if (existente != null && existente.Status != StatusVideo.Erro)
            return new IniciarPipelineResult(existente.Id, "already_queued", "Vídeo já está na fila.");

        // Busca canal do usuário (usa o primeiro canal ativo como referência)
        var canais = await canaisRepo.ListarPorUsuarioAsync(cmd.UsuarioId);
        var canal = canais.FirstOrDefault(c => c.Ativo)
            ?? throw new Domain.Exceptions.NotFoundException("Nenhum canal ativo encontrado. Cadastre um canal primeiro.");

        var video = new VideoFonte
        {
            Id = Guid.NewGuid(),
            CanalId = canal.Id,
            YoutubeVideoId = youtubeVideoId,
            Titulo = "",
            Status = StatusVideo.Detectado,
            CriadoEm = DateTime.UtcNow,
            AtualizadoEm = DateTime.UtcNow,
        };

        await videosRepo.AddAsync(video);

        // Publica na fila de download
        var msg = JsonSerializer.Serialize(new
        {
            video_id = video.Id,
            youtube_url = cmd.YoutubeUrl,
            youtube_video_id = youtubeVideoId,
            usuario_id = cmd.UsuarioId,
            plataformas = cmd.Plataformas
        });

        publisher.Publish(RabbitMqPublisher.Queues.Download, msg);

        return new IniciarPipelineResult(video.Id, "queued", "Pipeline iniciado com sucesso.");
    }

    private static string? ExtrairVideoId(string url)
    {
        try
        {
            var uri = new Uri(url);
            if (uri.Host.Contains("youtu.be"))
                return uri.AbsolutePath.TrimStart('/');

            var query = System.Web.HttpUtility.ParseQueryString(uri.Query);
            return query["v"];
        }
        catch
        {
            return null;
        }
    }
}
