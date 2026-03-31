using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pipeline.Application.Videos.Commands;
using Pipeline.Application.Videos.Queries;
using Pipeline.Api.Extensions;

namespace Pipeline.Api.Controllers;

[ApiController]
[Route("api/videos")]
[Authorize]
public class VideosController(
    IniciarPipelineHandler iniciarHandler,
    ListarVideosHandler listarHandler,
    GetVideoHandler getHandler) : ControllerBase
{
    [HttpPost("iniciar")]
    public async Task<IActionResult> IniciarPipeline([FromBody] IniciarPipelineRequest req)
    {
        var usuarioId = User.GetUsuarioId();
        if (string.IsNullOrWhiteSpace(req.YoutubeUrl))
            return BadRequest(new { error = "youtubeUrl é obrigatório" });

        try
        {
            var result = await iniciarHandler.Handle(new IniciarPipelineCommand(
                usuarioId, req.YoutubeUrl, req.Plataformas ?? ["tiktok", "instagram"]
            ));
            return Ok(result);
        }
        catch (Domain.Exceptions.NotFoundException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Domain.Exceptions.ValidationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] int pagina = 1, [FromQuery] int tamanhoPagina = 20)
    {
        var usuarioId = User.GetUsuarioId();
        var videos = await listarHandler.Handle(new ListarVideosQuery(usuarioId, pagina, tamanhoPagina));
        return Ok(videos);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var usuarioId = User.GetUsuarioId();
        var video = await getHandler.Handle(new GetVideoQuery(id, usuarioId));
        if (video == null) return NotFound();
        return Ok(video);
    }
}

public record IniciarPipelineRequest(string YoutubeUrl, string[]? Plataformas);
