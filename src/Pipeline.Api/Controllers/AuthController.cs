using Microsoft.AspNetCore.Mvc;
using Pipeline.Application.Auth.Commands;
using Pipeline.Domain.Exceptions;

namespace Pipeline.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(
    RegistrarUsuarioHandler registrarHandler,
    LoginHandler loginHandler) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest req)
    {
        try
        {
            var result = await registrarHandler.HandleAsync(
                new RegistrarUsuarioCommand(req.Nome, req.Email, req.Senha));
            return Ok(result);
        }
        catch (DomainException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest req)
    {
        try
        {
            var result = await loginHandler.HandleAsync(
                new LoginCommand(req.Email, req.Senha));
            return Ok(result);
        }
        catch (DomainException ex)
        {
            return Unauthorized(new { error = ex.Message });
        }
    }
}

public record RegisterRequest(string Nome, string Email, string Senha);
public record LoginRequest(string Email, string Senha);
