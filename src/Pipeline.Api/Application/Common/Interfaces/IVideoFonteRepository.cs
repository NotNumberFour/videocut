using Pipeline.Domain.Entities;
using Pipeline.Domain.Enums;

namespace Pipeline.Application.Common.Interfaces;

public interface IVideoFonteRepository
{
    Task<VideoFonte?> GetByIdAsync(Guid id);
    Task<VideoFonte?> GetByYoutubeIdAsync(string youtubeVideoId);
    Task<IEnumerable<VideoFonte>> ListarPorCanalAsync(Guid canalId);
    Task<IEnumerable<VideoFonte>> ListarPorUsuarioAsync(Guid usuarioId, int pagina = 1, int tamanhoPagina = 20);
    Task<IEnumerable<VideoFonte>> ListarPorStatusAsync(StatusVideo status);
    Task AddAsync(VideoFonte video);
    Task UpdateAsync(VideoFonte video);
    Task<int> CountPorUsuarioAsync(Guid usuarioId);
}
