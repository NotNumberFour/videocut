using Microsoft.EntityFrameworkCore;
using Pipeline.Application.Common.Interfaces;
using Pipeline.Domain.Entities;
using Pipeline.Infrastructure.Data;

namespace Pipeline.Infrastructure.Data.Repositories;

public class CanalMonitoradoRepository(AppDbContext db) : ICanalMonitoradoRepository
{
    public Task<CanalMonitorado?> GetByIdAsync(Guid id) =>
        db.CanaisMonitorados.FirstOrDefaultAsync(c => c.Id == id);

    public async Task<IEnumerable<CanalMonitorado>> ListByUsuarioAsync(Guid usuarioId) =>
        await db.CanaisMonitorados.Where(c => c.UsuarioId == usuarioId).ToListAsync();

    public async Task<IEnumerable<CanalMonitorado>> ListarPorUsuarioAsync(Guid usuarioId) =>
        await db.CanaisMonitorados.Where(c => c.UsuarioId == usuarioId).ToListAsync();

    public async Task<IEnumerable<CanalMonitorado>> ListarAtivosAsync() =>
        await db.CanaisMonitorados.Where(c => c.Ativo).ToListAsync();

    public async Task AddAsync(CanalMonitorado canal) =>
        await db.CanaisMonitorados.AddAsync(canal);

    public Task RemoveAsync(CanalMonitorado canal)
    {
        canal.DeletadoEm = DateTime.UtcNow;
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync() =>
        db.SaveChangesAsync();
}
