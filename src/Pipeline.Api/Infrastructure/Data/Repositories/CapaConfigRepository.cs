using Microsoft.EntityFrameworkCore;
using Pipeline.Application.Common.Interfaces;
using Pipeline.Domain.Entities;
using Pipeline.Domain.Enums;

namespace Pipeline.Infrastructure.Data.Repositories;

public class CapaConfigRepository(AppDbContext db) : ICapaConfigRepository
{
    public Task<CapaConfig?> GetByIdAsync(Guid id) =>
        db.CapasConfig.FirstOrDefaultAsync(c => c.Id == id);

    public Task<CapaConfig?> GetDefaultAsync(Guid usuarioId, Plataforma plataforma) =>
        db.CapasConfig.FirstOrDefaultAsync(c =>
            c.UsuarioId == usuarioId && c.Plataforma == plataforma && c.IsDefault);

    public async Task<IEnumerable<CapaConfig>> ListarPorUsuarioAsync(Guid usuarioId) =>
        await db.CapasConfig
            .Where(c => c.UsuarioId == usuarioId)
            .OrderBy(c => c.Plataforma)
            .ToListAsync();

    public async Task AddAsync(CapaConfig capa)
    {
        await db.CapasConfig.AddAsync(capa);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(CapaConfig capa)
    {
        capa.AtualizadoEm = DateTime.UtcNow;
        db.CapasConfig.Update(capa);
        await db.SaveChangesAsync();
    }

    public async Task RemoverAsync(CapaConfig capa)
    {
        capa.DeletadoEm = DateTime.UtcNow;
        await db.SaveChangesAsync();
    }

    public Task SaveChangesAsync() => db.SaveChangesAsync();
}
