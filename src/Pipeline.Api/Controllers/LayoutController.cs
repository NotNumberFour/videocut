using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pipeline.Application.Layout.Commands;
using Pipeline.Application.Layout.Queries;
using Pipeline.Application.Common.Interfaces;
using Pipeline.Domain.Enums;
using Pipeline.Api.Extensions;

namespace Pipeline.Api.Controllers;

[ApiController]
[Route("api/layout")]
[Authorize]
public class LayoutController(
    GetLayoutConfigHandler getHandler,
    SalvarLayoutConfigHandler salvarHandler,
    ICapaConfigRepository capaRepo) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var usuarioId = User.GetUsuarioId();
        var configs = await getHandler.HandleListar(new ListarLayoutConfigsQuery(usuarioId));
        return Ok(configs);
    }

    [HttpGet("{plataforma}")]
    public async Task<IActionResult> Get(string plataforma)
    {
        if (!Enum.TryParse<Plataforma>(plataforma, true, out var plat))
            return BadRequest(new { error = "Plataforma inválida. Use: TikTok, Instagram, YouTube" });

        var usuarioId = User.GetUsuarioId();
        var config = await getHandler.Handle(new GetLayoutConfigQuery(usuarioId, plat));
        return Ok(config);
    }

    [HttpPut("{plataforma}")]
    public async Task<IActionResult> Salvar(string plataforma, [FromBody] SalvarLayoutRequest req)
    {
        if (!Enum.TryParse<Plataforma>(plataforma, true, out var plat))
            return BadRequest(new { error = "Plataforma inválida." });

        var usuarioId = User.GetUsuarioId();
        var id = await salvarHandler.Handle(new SalvarLayoutConfigCommand(
            usuarioId, plat,
            req.CanvasLargura, req.CanvasAltura,
            req.FundoImagemPath, req.FundoCor ?? "#000000",
            req.VideoX, req.VideoY, req.VideoLargura, req.VideoAltura,
            req.VideoBordaRaio,
            req.CapaImagemPath, req.CapaGerarTitulo,
            req.CapaTituloFonte ?? "Arial", req.CapaTituloTamanho,
            req.CapaTituloCor ?? "#FFFFFF", req.CapaTituloCorFundo ?? "#00000099",
            req.CapaTituloX, req.CapaTituloY,
            req.CapaTituloLarguraMax, req.CapaTituloLinhasMax,
            req.CapaTituloAlinhamento ?? "center", req.Nome
        ));

        return Ok(new { id });
    }

    // === Capa Config ===

    [HttpGet("capa")]
    public async Task<IActionResult> ListarCapas()
    {
        var usuarioId = User.GetUsuarioId();
        var capas = await capaRepo.ListarPorUsuarioAsync(usuarioId);
        return Ok(capas);
    }

    [HttpGet("capa/{plataforma}")]
    public async Task<IActionResult> GetCapa(string plataforma)
    {
        if (!Enum.TryParse<Plataforma>(plataforma, true, out var plat))
            return BadRequest(new { error = "Plataforma inválida." });

        var usuarioId = User.GetUsuarioId();
        var capa = await capaRepo.GetDefaultAsync(usuarioId, plat);
        return Ok(capa);
    }

    [HttpPut("capa/{plataforma}")]
    public async Task<IActionResult> SalvarCapa(string plataforma, [FromBody] SalvarCapaRequest req)
    {
        if (!Enum.TryParse<Plataforma>(plataforma, true, out var plat))
            return BadRequest(new { error = "Plataforma inválida." });

        var usuarioId = User.GetUsuarioId();
        var existente = await capaRepo.GetDefaultAsync(usuarioId, plat);

        if (existente != null)
        {
            existente.FundoImagemPath = req.FundoImagemPath;
            existente.BackgroundColor = req.FundoCor ?? "#1a1a2e";
            existente.TextoAutomatico = req.TextoAutomatico;
            existente.TextoCustom = req.TextoCustom;
            existente.TextoX = req.TextoX;
            existente.TextoY = req.TextoY;
            existente.FonteTamanho = req.FonteTamanho;
            existente.FonteCor = req.FonteCor ?? "#FFFFFF";
            existente.FonteFamilia = req.FonteFamilia ?? "Arial";
            existente.AlinhamentoTexto = req.AlinhamentoTexto ?? "center";
            existente.TextoMaxLargura = req.TextoMaxLargura;
            existente.TextoMaxLinhas = req.TextoMaxLinhas;
            existente.Nome = req.Nome ?? string.Empty;
            await capaRepo.UpdateAsync(existente);
            return Ok(new { id = existente.Id });
        }

        var nova = new Domain.Entities.CapaConfig
        {
            Id = Guid.NewGuid(),
            UsuarioId = usuarioId,
            Plataforma = plat,
            IsDefault = true,
            FundoImagemPath = req.FundoImagemPath,
            BackgroundColor = req.FundoCor ?? "#1a1a2e",
            TextoAutomatico = req.TextoAutomatico,
            TextoCustom = req.TextoCustom,
            TextoX = req.TextoX,
            TextoY = req.TextoY,
            FonteTamanho = req.FonteTamanho,
            FonteCor = req.FonteCor ?? "#FFFFFF",
            FonteFamilia = req.FonteFamilia ?? "Arial",
            AlinhamentoTexto = req.AlinhamentoTexto ?? "center",
            TextoMaxLargura = req.TextoMaxLargura,
            TextoMaxLinhas = req.TextoMaxLinhas,
            Nome = req.Nome ?? string.Empty,
            CriadoEm = DateTime.UtcNow,
            AtualizadoEm = DateTime.UtcNow,
        };
        await capaRepo.AddAsync(nova);
        return Ok(new { id = nova.Id });
    }
}

public record SalvarLayoutRequest(
    int CanvasLargura, int CanvasAltura,
    string? FundoImagemPath, string? FundoCor,
    int VideoX, int VideoY, int VideoLargura, int VideoAltura,
    int VideoBordaRaio,
    string? CapaImagemPath, bool CapaGerarTitulo,
    string? CapaTituloFonte, int CapaTituloTamanho,
    string? CapaTituloCor, string? CapaTituloCorFundo,
    int CapaTituloX, int CapaTituloY,
    int CapaTituloLarguraMax, int CapaTituloLinhasMax,
    string? CapaTituloAlinhamento, string? Nome
);

public record SalvarCapaRequest(
    string? FundoImagemPath, string? FundoCor,
    bool TextoAutomatico, string? TextoCustom,
    int TextoX, int TextoY,
    int FonteTamanho, string? FonteCor, string? FonteFamilia,
    string? AlinhamentoTexto, int TextoMaxLargura, int TextoMaxLinhas,
    string? Nome
);
