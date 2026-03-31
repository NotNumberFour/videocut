using Pipeline.Application.Common.Interfaces;

namespace Pipeline.Application.Cortes.Queries;

public record ListarCortesQuery(Guid UsuarioId, int Pagina = 1, int TamanhoPagina = 20);
public record ListarCortesPorVideoQuery(Guid VideoId, Guid UsuarioId);

public record CorteDto(
    Guid Id,
    Guid VideoFonteId,
    string VideoTitulo,
    string Plataforma,
    int InicioSegundos,
    int FimSegundos,
    int DuracaoSegundos,
    string? ArquivoPath,
    string? ThumbnailPath,
    string? Titulo,
    string? Descricao,
    string? Hashtags,
    string Status,
    DateTime CriadoEm
);

public class ListarCortesHandler(ICorteVideoRepository repo, IVideoFonteRepository videosRepo)
{
    public async Task<IEnumerable<CorteDto>> Handle(ListarCortesQuery query)
    {
        var cortes = await repo.ListarPorUsuarioAsync(query.UsuarioId, query.Pagina, query.TamanhoPagina);
        return cortes.Select(c => new CorteDto(
            c.Id, c.VideoFonteId, c.VideoFonte?.Titulo ?? "",
            c.Plataforma.ToString(), c.InicioSegundos, c.FimSegundos,
            c.FimSegundos - c.InicioSegundos,
            c.ArquivoPath, c.ThumbnailPath, c.Titulo,
            c.Descricao, c.Hashtags, c.Status.ToString(), c.CriadoEm
        ));
    }

    public async Task<IEnumerable<CorteDto>> HandlePorVideo(ListarCortesPorVideoQuery query)
    {
        var video = await videosRepo.GetByIdAsync(query.VideoId);
        if (video == null || video.Canal.UsuarioId != query.UsuarioId)
            return [];

        var cortes = await repo.ListarPorVideoAsync(query.VideoId);
        return cortes.Select(c => new CorteDto(
            c.Id, c.VideoFonteId, video.Titulo,
            c.Plataforma.ToString(), c.InicioSegundos, c.FimSegundos,
            c.FimSegundos - c.InicioSegundos,
            c.ArquivoPath, c.ThumbnailPath, c.Titulo,
            c.Descricao, c.Hashtags, c.Status.ToString(), c.CriadoEm
        ));
    }
}
