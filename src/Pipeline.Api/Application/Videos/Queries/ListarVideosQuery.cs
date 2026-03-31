using Pipeline.Application.Common.Interfaces;
using Pipeline.Domain.Entities;
using Pipeline.Domain.Enums;

namespace Pipeline.Application.Videos.Queries;

public record ListarVideosQuery(Guid UsuarioId, int Pagina = 1, int TamanhoPagina = 20);

public record VideoDto(
    Guid Id,
    string YoutubeVideoId,
    string Titulo,
    int DuracaoSegundos,
    string Status,
    string? ArquivoPath,
    DateTime? BaixadoEm,
    string? ErroMensagem,
    DateTime CriadoEm,
    int TotalCortes
);

public class ListarVideosHandler(IVideoFonteRepository repo, ICorteVideoRepository cortesRepo)
{
    public async Task<IEnumerable<VideoDto>> Handle(ListarVideosQuery query)
    {
        var videos = await repo.ListarPorUsuarioAsync(query.UsuarioId, query.Pagina, query.TamanhoPagina);
        var result = new List<VideoDto>();

        foreach (var v in videos)
        {
            var cortes = await cortesRepo.ListarPorVideoAsync(v.Id);
            result.Add(new VideoDto(
                v.Id, v.YoutubeVideoId, v.Titulo, v.DuracaoSegundos,
                v.Status.ToString(), v.ArquivoPath, v.BaixadoEm,
                v.ErroMensagem, v.CriadoEm, cortes.Count()
            ));
        }

        return result;
    }
}

public record GetVideoQuery(Guid VideoId, Guid UsuarioId);

public class GetVideoHandler(IVideoFonteRepository repo, ICorteVideoRepository cortesRepo)
{
    public async Task<VideoDetalheDto?> Handle(GetVideoQuery query)
    {
        var video = await repo.GetByIdAsync(query.VideoId);
        if (video == null || video.Canal.UsuarioId != query.UsuarioId)
            return null;

        var cortes = await cortesRepo.ListarPorVideoAsync(video.Id);
        return new VideoDetalheDto(
            video.Id, video.YoutubeVideoId, video.Titulo,
            video.DuracaoSegundos, video.Status.ToString(),
            video.ArquivoPath, video.BaixadoEm, video.ErroMensagem,
            video.CriadoEm,
            cortes.Select(c => new CorteResumoDto(
                c.Id, c.Plataforma.ToString(), c.InicioSegundos,
                c.FimSegundos, c.Titulo, c.Status.ToString()
            )).ToList()
        );
    }
}

public record VideoDetalheDto(
    Guid Id,
    string YoutubeVideoId,
    string Titulo,
    int DuracaoSegundos,
    string Status,
    string? ArquivoPath,
    DateTime? BaixadoEm,
    string? ErroMensagem,
    DateTime CriadoEm,
    List<CorteResumoDto> Cortes
);

public record CorteResumoDto(
    Guid Id,
    string Plataforma,
    int InicioSegundos,
    int FimSegundos,
    string? Titulo,
    string Status
);
