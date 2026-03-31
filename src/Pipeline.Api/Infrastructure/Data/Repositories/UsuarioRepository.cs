using Microsoft.EntityFrameworkCore;
using Pipeline.Application.Common.Interfaces;
using Pipeline.Domain.Entities;
using Pipeline.Infrastructure.Data;

namespace Pipeline.Infrastructure.Data.Repositories;

public class UsuarioRepository(AppDbContext db) : IUsuarioRepository
{
    public Task<Usuario?> GetByIdAsync(Guid id) =>
        db.Usuarios.FirstOrDefaultAsync(u => u.Id == id);

    public Task<Usuario?> GetByEmailAsync(string email) =>
        db.Usuarios.FirstOrDefaultAsync(u => u.Email == email);

    public async Task AddAsync(Usuario usuario) =>
        await db.Usuarios.AddAsync(usuario);

    public Task SaveChangesAsync() =>
        db.SaveChangesAsync();
}
