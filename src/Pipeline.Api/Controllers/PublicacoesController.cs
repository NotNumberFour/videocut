using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pipeline.Application.Publicacoes.Queries;
using Pipeline.Api.Extensions;

namespace Pipeline.Api.Controllers;

[ApiController]
[Route("api/publicacoes")]
[Authorize]
public class PublicacoesController(
    ListarPublicacoesHandler listarHandler,
    RetentarPublicacaoHandler retentarHandler) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] int pagina = 1, [FromQuery] int tamanhoPagina = 20)
    {
        var usuarioId = User.GetUsuarioId();
        var pubs = await listarHandler.Handle(new ListarPublicacoesQuery(usuarioId, pagina, tamanhoPagina));
        return Ok(pubs);
    }

    [HttpPost("{id:guid}/retentar")]
    public async Task<IActionResult> Retentar(Guid id)
    {
        var usuarioId = User.GetUsuarioId();
        try
        {
            await retentarHandler.Handle(new RetentarPublicacaoCommand(id, usuarioId));
            return NoContent();
        }
        catch (Domain.Exceptions.NotFoundException) { return NotFound(); }
        catch (Domain.Exceptions.UnauthorizedException) { return Forbid(); }
    }
}
