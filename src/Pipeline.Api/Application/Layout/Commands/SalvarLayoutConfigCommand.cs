using Pipeline.Application.Common.Interfaces;
using Pipeline.Domain.Entities;
using Pipeline.Domain.Enums;

namespace Pipeline.Application.Layout.Commands;

public record SalvarLayoutConfigCommand(
    Guid UsuarioId,
    Plataforma Plataforma,
    int CanvasLargura,
    int CanvasAltura,
    string? FundoImagemPath,
    string FundoCor,
    int VideoX,
    int VideoY,
    int VideoLargura,
    int VideoAltura,
    int VideoBordaRaio,
    string? CapaImagemPath,
    bool CapaGerarTitulo,
    string CapaTituloFonte,
    int CapaTituloTamanho,
    string CapaTituloCor,
    string CapaTituloCorFundo,
    int CapaTituloX,
    int CapaTituloY,
    int CapaTituloLarguraMax,
    int CapaTituloLinhasMax,
    string CapaTituloAlinhamento,
    string? Nome
);

public class SalvarLayoutConfigHandler(ILayoutConfigRepository repo)
{
    public async Task<Guid> Handle(SalvarLayoutConfigCommand cmd)
    {
        var existente = await repo.GetByUsuarioPlataformaAsync(cmd.UsuarioId, cmd.Plataforma);

        if (existente != null)
        {
            AplicarCampos(existente, cmd);
            await repo.UpdateAsync(existente);
            return existente.Id;
        }

        var novo = new LayoutConfig
        {
            Id = Guid.NewGuid(),
            UsuarioId = cmd.UsuarioId,
            CriadoEm = DateTime.UtcNow,
            AtualizadoEm = DateTime.UtcNow,
        };
        AplicarCampos(novo, cmd);
        await repo.AddAsync(novo);
        return novo.Id;
    }

    private static void AplicarCampos(LayoutConfig l, SalvarLayoutConfigCommand cmd)
    {
        l.Plataforma = cmd.Plataforma;
        l.CanvasLargura = cmd.CanvasLargura;
        l.CanvasAltura = cmd.CanvasAltura;
        l.FundoImagemPath = cmd.FundoImagemPath;
        l.FundoCor = cmd.FundoCor;
        l.VideoX = cmd.VideoX;
        l.VideoY = cmd.VideoY;
        l.VideoLargura = cmd.VideoLargura;
        l.VideoAltura = cmd.VideoAltura;
        l.VideoBordaRaio = cmd.VideoBordaRaio;
        l.CapaImagemPath = cmd.CapaImagemPath;
        l.CapaGerarTitulo = cmd.CapaGerarTitulo;
        l.CapaTituloFonte = cmd.CapaTituloFonte;
        l.CapaTituloTamanho = cmd.CapaTituloTamanho;
        l.CapaTituloCor = cmd.CapaTituloCor;
        l.CapaTituloCorFundo = cmd.CapaTituloCorFundo;
        l.CapaTituloX = cmd.CapaTituloX;
        l.CapaTituloY = cmd.CapaTituloY;
        l.CapaTituloLarguraMax = cmd.CapaTituloLarguraMax;
        l.CapaTituloLinhasMax = cmd.CapaTituloLinhasMax;
        l.CapaTituloAlinhamento = cmd.CapaTituloAlinhamento;
        l.Nome = string.IsNullOrWhiteSpace(cmd.Nome) ? "" : cmd.Nome;
        l.Ativo = true;
    }
}
