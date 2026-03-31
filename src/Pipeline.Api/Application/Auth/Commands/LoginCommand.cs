using Pipeline.Application.Common.Interfaces;
using Pipeline.Domain.Exceptions;

namespace Pipeline.Application.Auth.Commands;

public record LoginCommand(string Email, string Senha);

public record LoginResult(Guid Id, string Nome, string Email, string Token);

public class LoginHandler(
    IUsuarioRepository usuarioRepo,
    IJwtService jwtService)
{
    public async Task<LoginResult> HandleAsync(LoginCommand cmd)
    {
        var usuario = await usuarioRepo.GetByEmailAsync(cmd.Email.ToLower().Trim())
            ?? throw new CredenciaisInvalidasException();

        if (!BCrypt.Net.BCrypt.Verify(cmd.Senha, usuario.SenhaHash))
            throw new CredenciaisInvalidasException();

        var token = jwtService.GenerateToken(usuario);
        return new LoginResult(usuario.Id, usuario.Nome, usuario.Email, token);
    }
}
