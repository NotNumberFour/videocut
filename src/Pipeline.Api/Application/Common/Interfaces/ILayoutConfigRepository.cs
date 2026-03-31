using Pipeline.Domain.Entities;
using Pipeline.Domain.Enums;

namespace Pipeline.Application.Common.Interfaces;

public interface ILayoutConfigRepository
{
    Task<LayoutConfig?> GetByIdAsync(Guid id);
    Task<LayoutConfig?> GetDefaultAsync(Guid usuarioId, Plataforma plataforma);
    Task<LayoutConfig?> GetByUsuarioPlataformaAsync(Guid usuarioId, Plataforma plataforma);
    Task<IEnumerable<LayoutConfig>> ListarPorUsuarioAsync(Guid usuarioId);
    Task AddAsync(LayoutConfig layout);
    Task UpdateAsync(LayoutConfig layout);
    Task RemoverAsync(LayoutConfig layout);
    Task SaveChangesAsync();
}
