using Microsoft.EntityFrameworkCore;
using Pipeline.Application.Common.Interfaces;
using Pipeline.Domain.Entities;
using Pipeline.Domain.Enums;
using Pipeline.Infrastructure.Data;

namespace Pipeline.Infrastructure.Data.Repositories;

public class ContaSocialRepository(AppDbContext db) : IContaSocialRepository
{
    public Task<ContaSocial?> GetByIdAsync(Guid id) =>
        db.ContasSociais.FirstOrDefaultAsync(c => c.Id == id);

    public Task<ContaSocial?> GetByUsuarioPlataformaAsync(Guid usuarioId, Plataforma plataforma) =>
        db.ContasSociais.FirstOrDefaultAsync(c => c.UsuarioId == usuarioId && c.Plataforma == plataforma);

    public async Task<IEnumerable<ContaSocial>> ListByUsuarioAsync(Guid usuarioId) =>
        await db.ContasSociais.Where(c => c.UsuarioId == usuarioId).ToListAsync();

    public async Task AddAsync(ContaSocial conta) =>
        await db.ContasSociais.AddAsync(conta);

    public Task RemoveAsync(ContaSocial conta)
    {
        conta.DeletadoEm = DateTime.UtcNow;
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync() =>
        db.SaveChangesAsync();
}
