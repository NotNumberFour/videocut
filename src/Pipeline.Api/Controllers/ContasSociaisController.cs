using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pipeline.Application.ContasSociais.Commands;
using Pipeline.Application.ContasSociais.Queries;
using Pipeline.Api.Extensions;
using Pipeline.Domain.Exceptions;

namespace Pipeline.Api.Controllers;

[ApiController]
[Route("api/contas-sociais")]
[Authorize]
public class ContasSociaisController(
    ConectarContaHandler conectarHandler,
    DesconectarContaHandler desconectarHandler,
    ListarContasHandler listarHandler,
    GetStatusConexaoHandler statusHandler) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var userId = User.GetUserId();
        var result = await listarHandler.HandleAsync(new ListarContasQuery(userId));
        return Ok(result);
    }

    [HttpPost("{platform}/conectar")]
    public async Task<IActionResult> Conectar(string platform)
    {
        var userId = User.GetUserId();
        try
        {
            var result = await conectarHandler.HandleAsync(
                new ConectarContaCommand(userId, platform));
            return Ok(result);
        }
        catch (ArgumentException)
        {
            return BadRequest(new { error = $"Plataforma '{platform}' inválida." });
        }
    }

    [HttpGet("{platform}/status")]
    public async Task<IActionResult> Status(string platform)
    {
        var userId = User.GetUserId();
        try
        {
            var result = await statusHandler.HandleAsync(
                new GetStatusConexaoQuery(userId, platform));
            return Ok(result);
        }
        catch (ArgumentException)
        {
            return BadRequest(new { error = $"Plataforma '{platform}' inválida." });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Desconectar(Guid id)
    {
        var userId = User.GetUserId();
        try
        {
            await desconectarHandler.HandleAsync(new DesconectarContaCommand(userId, id));
            return NoContent();
        }
        catch (DomainException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }
}
