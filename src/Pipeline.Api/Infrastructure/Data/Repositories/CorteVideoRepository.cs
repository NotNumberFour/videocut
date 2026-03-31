using Microsoft.EntityFrameworkCore;
using Pipeline.Application.Common.Interfaces;
using Pipeline.Domain.Entities;
using Pipeline.Domain.Enums;

namespace Pipeline.Infrastructure.Data.Repositories;

public class CorteVideoRepository(AppDbContext db) : ICorteVideoRepository
{
    public Task<CorteVideo?> GetByIdAsync(Guid id) =>
        db.CortesVideo
            .Include(c => c.VideoFonte)
            .Include(c => c.Publicacoes)
            .FirstOrDefaultAsync(c => c.Id == id);

    public async Task<IEnumerable<CorteVideo>> ListarPorVideoAsync(Guid videoFonteId) =>
        await db.CortesVideo
            .Include(c => c.Publicacoes)
            .Where(c => c.VideoFonteId == videoFonteId)
            .OrderBy(c => c.InicioSegundos)
            .ToListAsync();

    public async Task<IEnumerable<CorteVideo>> ListarPorUsuarioAsync(Guid usuarioId, int pagina = 1, int tamanhoPagina = 20) =>
        await db.CortesVideo
            .Include(c => c.VideoFonte).ThenInclude(v => v.Canal)
            .Include(c => c.Publicacoes)
            .Where(c => c.VideoFonte.Canal.UsuarioId == usuarioId)
            .OrderByDescending(c => c.CriadoEm)
            .Skip((pagina - 1) * tamanhoPagina)
            .Take(tamanhoPagina)
            .ToListAsync();

    public async Task<IEnumerable<CorteVideo>> ListarPorStatusAsync(StatusVideo status) =>
        await db.CortesVideo
            .Include(c => c.VideoFonte)
            .Where(c => c.Status == status)
            .ToListAsync();

    public async Task AddAsync(CorteVideo corte)
    {
        await db.CortesVideo.AddAsync(corte);
        await db.SaveChangesAsync();
    }

    public async Task AddRangeAsync(IEnumerable<CorteVideo> cortes)
    {
        await db.CortesVideo.AddRangeAsync(cortes);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(CorteVideo corte)
    {
        corte.AtualizadoEm = DateTime.UtcNow;
        db.CortesVideo.Update(corte);
        await db.SaveChangesAsync();
    }
}
