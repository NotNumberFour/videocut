using Pipeline.Domain.Enums;

namespace Pipeline.Domain.Entities;

public class CapaConfig : BaseEntity
{
    public Guid UsuarioId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public Plataforma Plataforma { get; set; }
    public bool IsDefault { get; set; } = false;

    public string? BackgroundImagePath { get; set; }
    public string? FundoImagemPath { get => BackgroundImagePath; set => BackgroundImagePath = value; }
    public string BackgroundColor { get; set; } = "#1a1a2e";

    public bool TextoAutomatico { get; set; } = true;
    public string? TextoCustom { get; set; }

    public int TextoX { get; set; } = 50;
    public int TextoY { get; set; } = 900;
    public int FonteTamanho { get; set; } = 64;
    public string FonteCor { get; set; } = "#FFFFFF";
    public string FonteFamilia { get; set; } = "Arial";
    public string AlinhamentoTexto { get; set; } = "center";
    public int TextoMaxLargura { get; set; } = 980;
    public int TextoMaxLinhas { get; set; } = 3;

    public Usuario Usuario { get; set; } = null!;
}
