using Pipeline.Domain.Entities;

namespace Pipeline.Application.Common.Interfaces;

public interface ICanalMonitoradoRepository
{
    Task<CanalMonitorado?> GetByIdAsync(Guid id);
    Task<IEnumerable<CanalMonitorado>> ListByUsuarioAsync(Guid usuarioId);
    Task<IEnumerable<CanalMonitorado>> ListarPorUsuarioAsync(Guid usuarioId);
    Task<IEnumerable<CanalMonitorado>> ListarAtivosAsync();
    Task AddAsync(CanalMonitorado canal);
    Task RemoveAsync(CanalMonitorado canal);
    Task SaveChangesAsync();
}
