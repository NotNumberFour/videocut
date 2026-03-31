using Microsoft.EntityFrameworkCore;
using Pipeline.Application.Common.Interfaces;
using Pipeline.Domain.Entities;
using Pipeline.Domain.Enums;

namespace Pipeline.Infrastructure.Data.Repositories;

public class LayoutConfigRepository(AppDbContext db) : ILayoutConfigRepository
{
    public Task<LayoutConfig?> GetByIdAsync(Guid id) =>
        db.LayoutsConfig.FirstOrDefaultAsync(l => l.Id == id);

    public Task<LayoutConfig?> GetDefaultAsync(Guid usuarioId, Plataforma plataforma) =>
        db.LayoutsConfig.FirstOrDefaultAsync(l =>
            l.UsuarioId == usuarioId && l.Plataforma == plataforma && l.IsDefault);

    public Task<LayoutConfig?> GetByUsuarioPlataformaAsync(Guid usuarioId, Plataforma plataforma) =>
        db.LayoutsConfig.FirstOrDefaultAsync(l =>
            l.UsuarioId == usuarioId && l.Plataforma == plataforma);

    public async Task<IEnumerable<LayoutConfig>> ListarPorUsuarioAsync(Guid usuarioId) =>
        await db.LayoutsConfig
            .Where(l => l.UsuarioId == usuarioId)
            .OrderBy(l => l.Plataforma)
            .ToListAsync();

    public async Task AddAsync(LayoutConfig layout)
    {
        await db.LayoutsConfig.AddAsync(layout);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(LayoutConfig layout)
    {
        layout.AtualizadoEm = DateTime.UtcNow;
        db.LayoutsConfig.Update(layout);
        await db.SaveChangesAsync();
    }

    public async Task RemoverAsync(LayoutConfig layout)
    {
        layout.DeletadoEm = DateTime.UtcNow;
        await db.SaveChangesAsync();
    }

    public Task SaveChangesAsync() => db.SaveChangesAsync();
}
