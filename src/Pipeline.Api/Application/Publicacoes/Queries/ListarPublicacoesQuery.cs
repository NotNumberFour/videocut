using Pipeline.Application.Common.Interfaces;
using Pipeline.Domain.Enums;
using Pipeline.Infrastructure.Services;
using System.Text.Json;

namespace Pipeline.Application.Publicacoes.Queries;

public record ListarPublicacoesQuery(Guid UsuarioId, int Pagina = 1, int TamanhoPagina = 20);

public record PublicacaoDto(
    Guid Id,
    Guid CorteId,
    string CorteVideoTitulo,
    string Plataforma,
    string Status,
    DateTime? PublicadoEm,
    string? UrlPublicada,
    string? ErroMensagem,
    int Tentativas,
    DateTime CriadoEm
);

public class ListarPublicacoesHandler(IPublicacaoRepository repo)
{
    public async Task<IEnumerable<PublicacaoDto>> Handle(ListarPublicacoesQuery query)
    {
        var pubs = await repo.ListarPorUsuarioAsync(query.UsuarioId, query.Pagina, query.TamanhoPagina);
        return pubs.Select(p => new PublicacaoDto(
            p.Id, p.CorteId,
            p.Corte?.VideoFonte?.Titulo ?? "",
            p.Plataforma.ToString(), p.Status.ToString(),
            p.PublicadoEm, p.UrlPublicada, p.ErroMensagem,
            p.Tentativas, p.CriadoEm
        ));
    }
}

public record RetentarPublicacaoCommand(Guid PublicacaoId, Guid UsuarioId);

public class RetentarPublicacaoHandler(
    IPublicacaoRepository repo,
    ICorteVideoRepository cortesRepo,
    IRabbitMqPublisher publisher)
{
    public async Task Handle(RetentarPublicacaoCommand cmd)
    {
        var pub = await repo.GetByIdAsync(cmd.PublicacaoId)
            ?? throw new Domain.Exceptions.NotFoundException("Publicação não encontrada.");

        if (pub.Corte.VideoFonte.Canal.UsuarioId != cmd.UsuarioId)
            throw new Domain.Exceptions.UnauthorizedException("Sem permissão.");

        pub.Status = StatusPublicacao.Pendente;
        pub.ErroMensagem = null;
        pub.Tentativas = 0;
        await repo.UpdateAsync(pub);

        var msg = JsonSerializer.Serialize(new
        {
            publicacao_id = pub.Id,
            corte_id = pub.CorteId,
            plataforma = pub.Plataforma.ToString().ToLower(),
            video_path = pub.Corte.ArquivoPath,
            thumbnail_path = pub.Corte.ThumbnailPath,
            titulo = pub.Corte.Titulo,
            descricao = pub.Corte.Descricao,
            hashtags = pub.Corte.Hashtags,
            usuario_id = cmd.UsuarioId
        });

        publisher.Publish(RabbitMqPublisher.Queues.Publish, msg);
    }
}
