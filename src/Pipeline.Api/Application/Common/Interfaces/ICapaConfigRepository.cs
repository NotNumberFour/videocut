using Pipeline.Domain.Entities;
using Pipeline.Domain.Enums;

namespace Pipeline.Application.Common.Interfaces;

public interface ICapaConfigRepository
{
    Task<CapaConfig?> GetByIdAsync(Guid id);
    Task<CapaConfig?> GetDefaultAsync(Guid usuarioId, Plataforma plataforma);
    Task<IEnumerable<CapaConfig>> ListarPorUsuarioAsync(Guid usuarioId);
    Task AddAsync(CapaConfig capa);
    Task UpdateAsync(CapaConfig capa);
    Task RemoverAsync(CapaConfig capa);
    Task SaveChangesAsync();
}
