using Microsoft.EntityFrameworkCore;
using Pipeline.Application.Common.Interfaces;
using Pipeline.Domain.Entities;
using Pipeline.Domain.Enums;

namespace Pipeline.Infrastructure.Data.Repositories;

public class PublicacaoRepository(AppDbContext db) : IPublicacaoRepository
{
    public Task<Publicacao?> GetByIdAsync(Guid id) =>
        db.Publicacoes
            .Include(p => p.Corte).ThenInclude(c => c.VideoFonte)
            .FirstOrDefaultAsync(p => p.Id == id);

    public async Task<IEnumerable<Publicacao>> ListarPorCorteAsync(Guid corteId) =>
        await db.Publicacoes
            .Where(p => p.CorteId == corteId)
            .ToListAsync();

    public async Task<IEnumerable<Publicacao>> ListarPorUsuarioAsync(Guid usuarioId, int pagina = 1, int tamanhoPagina = 20) =>
        await db.Publicacoes
            .Include(p => p.Corte).ThenInclude(c => c.VideoFonte).ThenInclude(v => v.Canal)
            .Where(p => p.Corte.VideoFonte.Canal.UsuarioId == usuarioId)
            .OrderByDescending(p => p.CriadoEm)
            .Skip((pagina - 1) * tamanhoPagina)
            .Take(tamanhoPagina)
            .ToListAsync();

    public async Task<IEnumerable<Publicacao>> ListarPendentesAsync() =>
        await db.Publicacoes
            .Include(p => p.Corte).ThenInclude(c => c.VideoFonte)
            .Where(p => p.Status == StatusPublicacao.Pendente && p.Tentativas < 3)
            .ToListAsync();

    public async Task AddAsync(Publicacao publicacao)
    {
        await db.Publicacoes.AddAsync(publicacao);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Publicacao publicacao)
    {
        publicacao.AtualizadoEm = DateTime.UtcNow;
        db.Publicacoes.Update(publicacao);
        await db.SaveChangesAsync();
    }
}
