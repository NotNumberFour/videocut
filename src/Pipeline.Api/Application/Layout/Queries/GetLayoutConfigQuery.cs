using Pipeline.Application.Common.Interfaces;
using Pipeline.Domain.Entities;
using Pipeline.Domain.Enums;

namespace Pipeline.Application.Layout.Queries;

public record GetLayoutConfigQuery(Guid UsuarioId, Plataforma Plataforma);
public record ListarLayoutConfigsQuery(Guid UsuarioId);

public record LayoutConfigDto(
    Guid? Id,
    string Plataforma,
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

public class GetLayoutConfigHandler(ILayoutConfigRepository repo)
{
    public async Task<LayoutConfigDto> Handle(GetLayoutConfigQuery query)
    {
        var config = await repo.GetByUsuarioPlataformaAsync(query.UsuarioId, query.Plataforma);

        if (config == null)
            return DefaultLayoutConfig(query.Plataforma);

        return ToDto(config);
    }

    public async Task<IEnumerable<LayoutConfigDto>> HandleListar(ListarLayoutConfigsQuery query)
    {
        var configs = await repo.ListarPorUsuarioAsync(query.UsuarioId);
        var result = new List<LayoutConfigDto>();

        // Garante um config por plataforma
        foreach (var plataforma in Enum.GetValues<Plataforma>())
        {
            var config = configs.FirstOrDefault(c => c.Plataforma == plataforma);
            result.Add(config != null ? ToDto(config) : DefaultLayoutConfig(plataforma));
        }

        return result;
    }

    private static LayoutConfigDto ToDto(LayoutConfig c) => new(
        c.Id, c.Plataforma.ToString(), c.CanvasLargura, c.CanvasAltura,
        c.FundoImagemPath, c.FundoCor, c.VideoX, c.VideoY, c.VideoLargura, c.VideoAltura,
        c.VideoBordaRaio, c.CapaImagemPath, c.CapaGerarTitulo,
        c.CapaTituloFonte, c.CapaTituloTamanho, c.CapaTituloCor, c.CapaTituloCorFundo,
        c.CapaTituloX, c.CapaTituloY, c.CapaTituloLarguraMax, c.CapaTituloLinhasMax,
        c.CapaTituloAlinhamento, c.Nome
    );

    private static LayoutConfigDto DefaultLayoutConfig(Plataforma plataforma)
    {
        var (w, h) = plataforma == Plataforma.YouTube ? (1920, 1080) : (1080, 1920);
        return new LayoutConfigDto(
            null, plataforma.ToString(), w, h, null, "#000000",
            0, 0, w, h, 0, null, true,
            "Arial", 72, "#FFFFFF", "#00000099",
            40, h - 200, w - 80, 3, "center", null
        );
    }
}
