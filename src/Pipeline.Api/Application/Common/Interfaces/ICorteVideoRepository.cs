using Pipeline.Domain.Entities;
using Pipeline.Domain.Enums;

namespace Pipeline.Application.Common.Interfaces;

public interface ICorteVideoRepository
{
    Task<CorteVideo?> GetByIdAsync(Guid id);
    Task<IEnumerable<CorteVideo>> ListarPorVideoAsync(Guid videoFonteId);
    Task<IEnumerable<CorteVideo>> ListarPorUsuarioAsync(Guid usuarioId, int pagina = 1, int tamanhoPagina = 20);
    Task<IEnumerable<CorteVideo>> ListarPorStatusAsync(StatusVideo status);
    Task AddAsync(CorteVideo corte);
    Task AddRangeAsync(IEnumerable<CorteVideo> cortes);
    Task UpdateAsync(CorteVideo corte);
}
