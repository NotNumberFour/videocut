using Pipeline.Domain.Entities;

namespace Pipeline.Application.Common.Interfaces;

public interface IUsuarioRepository
{
    Task<Usuario?> GetByIdAsync(Guid id);
    Task<Usuario?> GetByEmailAsync(string email);
    Task AddAsync(Usuario usuario);
    Task SaveChangesAsync();
}
