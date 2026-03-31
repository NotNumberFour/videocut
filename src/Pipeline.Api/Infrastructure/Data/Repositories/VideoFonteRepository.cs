using Microsoft.EntityFrameworkCore;
using Pipeline.Application.Common.Interfaces;
using Pipeline.Domain.Entities;
using Pipeline.Domain.Enums;

namespace Pipeline.Infrastructure.Data.Repositories;

public class VideoFonteRepository(AppDbContext db) : IVideoFonteRepository
{
    public Task<VideoFonte?> GetByIdAsync(Guid id) =>
        db.VideosFonte.Include(v => v.Canal).FirstOrDefaultAsync(v => v.Id == id);

    public Task<VideoFonte?> GetByYoutubeIdAsync(string youtubeVideoId) =>
        db.VideosFonte.FirstOrDefaultAsync(v => v.YoutubeVideoId == youtubeVideoId);

    public async Task<IEnumerable<VideoFonte>> ListarPorCanalAsync(Guid canalId) =>
        await db.VideosFonte
            .Where(v => v.CanalId == canalId)
            .OrderByDescending(v => v.CriadoEm)
            .ToListAsync();

    public async Task<IEnumerable<VideoFonte>> ListarPorUsuarioAsync(Guid usuarioId, int pagina = 1, int tamanhoPagina = 20) =>
        await db.VideosFonte
            .Include(v => v.Canal)
            .Where(v => v.Canal.UsuarioId == usuarioId)
            .OrderByDescending(v => v.CriadoEm)
            .Skip((pagina - 1) * tamanhoPagina)
            .Take(tamanhoPagina)
            .ToListAsync();

    public async Task<IEnumerable<VideoFonte>> ListarPorStatusAsync(StatusVideo status) =>
        await db.VideosFonte
            .Include(v => v.Canal)
            .Where(v => v.Status == status)
            .ToListAsync();

    public async Task AddAsync(VideoFonte video)
    {
        await db.VideosFonte.AddAsync(video);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(VideoFonte video)
    {
        video.AtualizadoEm = DateTime.UtcNow;
        db.VideosFonte.Update(video);
        await db.SaveChangesAsync();
    }

    public Task<int> CountPorUsuarioAsync(Guid usuarioId) =>
        db.VideosFonte.CountAsync(v => v.Canal.UsuarioId == usuarioId);
}
