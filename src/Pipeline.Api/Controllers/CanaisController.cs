using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pipeline.Application.Canais.Commands;
using Pipeline.Application.Canais.Queries;
using Pipeline.Api.Extensions;
using Pipeline.Domain.Exceptions;

namespace Pipeline.Api.Controllers;

[ApiController]
[Route("api/canais")]
[Authorize]
public class CanaisController(
    AdicionarCanalHandler adicionarHandler,
    ListarCanaisHandler listarHandler,
    Pipeline.Application.Common.Interfaces.ICanalMonitoradoRepository canalRepo) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var userId = User.GetUserId();
        var result = await listarHandler.HandleAsync(new ListarCanaisQuery(userId));
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Adicionar([FromBody] AdicionarCanalRequest req)
    {
        var userId = User.GetUserId();
        var result = await adicionarHandler.HandleAsync(new AdicionarCanalCommand(
            userId,
            req.YoutubeChannelId,
            req.Nome,
            req.IntervaloMinutos,
            req.PlataformasDestino));
        return Created($"/api/canais/{result.Id}", result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Remover(Guid id)
    {
        var userId = User.GetUserId();
        var canal = await canalRepo.GetByIdAsync(id);
        if (canal is null || canal.UsuarioId != userId)
            return NotFound();

        await canalRepo.RemoveAsync(canal);
        await canalRepo.SaveChangesAsync();
        return NoContent();
    }
}

public record AdicionarCanalRequest(
    string YoutubeChannelId,
    string Nome,
    int IntervaloMinutos,
    List<string> PlataformasDestino);
