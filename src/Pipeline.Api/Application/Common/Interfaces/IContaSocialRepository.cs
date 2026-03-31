using Pipeline.Domain.Entities;
using Pipeline.Domain.Enums;

namespace Pipeline.Application.Common.Interfaces;

public interface IContaSocialRepository
{
    Task<ContaSocial?> GetByIdAsync(Guid id);
    Task<ContaSocial?> GetByUsuarioPlataformaAsync(Guid usuarioId, Plataforma plataforma);
    Task<IEnumerable<ContaSocial>> ListByUsuarioAsync(Guid usuarioId);
    Task AddAsync(ContaSocial conta);
    Task RemoveAsync(ContaSocial conta);
    Task SaveChangesAsync();
}
