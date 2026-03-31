using Pipeline.Application.Common.Interfaces;
using Pipeline.Domain.Entities;
using Pipeline.Domain.Exceptions;

namespace Pipeline.Application.Auth.Commands;

public record RegistrarUsuarioCommand(string Nome, string Email, string Senha);

public record RegistrarUsuarioResult(Guid Id, string Nome, string Email, string Token);

public class RegistrarUsuarioHandler(
    IUsuarioRepository usuarioRepo,
    IJwtService jwtService)
{
    public async Task<RegistrarUsuarioResult> HandleAsync(RegistrarUsuarioCommand cmd)
    {
        if (await usuarioRepo.GetByEmailAsync(cmd.Email) is not null)
            throw new EmailJaCadastradoException();

        var usuario = new Usuario
        {
            Nome = cmd.Nome,
            Email = cmd.Email.ToLower().Trim(),
            SenhaHash = BCrypt.Net.BCrypt.HashPassword(cmd.Senha)
        };

        await usuarioRepo.AddAsync(usuario);
        await usuarioRepo.SaveChangesAsync();

        var token = jwtService.GenerateToken(usuario);
        return new RegistrarUsuarioResult(usuario.Id, usuario.Nome, usuario.Email, token);
    }
}
