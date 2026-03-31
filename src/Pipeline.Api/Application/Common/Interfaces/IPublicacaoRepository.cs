using Pipeline.Domain.Entities;
using Pipeline.Domain.Enums;

namespace Pipeline.Application.Common.Interfaces;

public interface IPublicacaoRepository
{
    Task<Publicacao?> GetByIdAsync(Guid id);
    Task<IEnumerable<Publicacao>> ListarPorCorteAsync(Guid corteId);
    Task<IEnumerable<Publicacao>> ListarPorUsuarioAsync(Guid usuarioId, int pagina = 1, int tamanhoPagina = 20);
    Task<IEnumerable<Publicacao>> ListarPendentesAsync();
    Task AddAsync(Publicacao publicacao);
    Task UpdateAsync(Publicacao publicacao);
}
