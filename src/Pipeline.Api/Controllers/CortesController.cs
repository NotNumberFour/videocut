using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pipeline.Application.Cortes.Commands;
using Pipeline.Application.Cortes.Queries;
using Pipeline.Api.Extensions;

namespace Pipeline.Api.Controllers;

[ApiController]
[Route("api/cortes")]
[Authorize]
public class CortesController(
    ListarCortesHandler listarHandler,
    AtualizarCorteHandler atualizarHandler) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] int pagina = 1, [FromQuery] int tamanhoPagina = 20)
    {
        var usuarioId = User.GetUsuarioId();
        var cortes = await listarHandler.Handle(new ListarCortesQuery(usuarioId, pagina, tamanhoPagina));
        return Ok(cortes);
    }

    [HttpGet("video/{videoId:guid}")]
    public async Task<IActionResult> ListarPorVideo(Guid videoId)
    {
        var usuarioId = User.GetUsuarioId();
        var cortes = await listarHandler.HandlePorVideo(new ListarCortesPorVideoQuery(videoId, usuarioId));
        return Ok(cortes);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Atualizar(Guid id, [FromBody] AtualizarCorteRequest req)
    {
        var usuarioId = User.GetUsuarioId();
        try
        {
            await atualizarHandler.Handle(new AtualizarCorteCommand(
                id, usuarioId, req.Titulo, req.Descricao, req.Hashtags
            ));
            return NoContent();
        }
        catch (Domain.Exceptions.NotFoundException) { return NotFound(); }
        catch (Domain.Exceptions.UnauthorizedException) { return Forbid(); }
    }
}

public record AtualizarCorteRequest(string? Titulo, string? Descricao, string? Hashtags);
