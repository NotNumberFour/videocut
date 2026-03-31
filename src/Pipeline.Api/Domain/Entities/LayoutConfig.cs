using Pipeline.Domain.Enums;

namespace Pipeline.Domain.Entities;

public class LayoutConfig : BaseEntity
{
    public Guid UsuarioId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public Plataforma Plataforma { get; set; }
    public bool IsDefault { get; set; } = false;

    public int CanvasWidth { get; set; } = 1080;
    public int CanvasHeight { get; set; } = 1920;
    public string BackgroundColor { get; set; } = "#000000";
    public string? BackgroundImagePath { get; set; }

    // Aliases (helpers) - mantém compatibilidade com API antiga em português
    public int CanvasLargura { get => CanvasWidth; set => CanvasWidth = value; }
    public int CanvasAltura { get => CanvasHeight; set => CanvasHeight = value; }
    public int VideoLargura { get => VideoWidth; set => VideoWidth = value; }
    public int VideoAltura { get => VideoHeight; set => VideoHeight = value; }
    public string? FundoImagemPath { get => BackgroundImagePath; set => BackgroundImagePath = value; }
    public string FundoCor { get => BackgroundColor; set => BackgroundColor = value; }

    public int VideoX { get; set; } = 0;
    public int VideoY { get; set; } = 0;
    public int VideoWidth { get; set; } = 1080;
    public int VideoHeight { get; set; } = 1920;

    public int VideoBordaRaio { get; set; } = 0;

    public string? CapaImagemPath { get; set; }
    public bool CapaGerarTitulo { get; set; } = true;
    public string CapaTituloFonte { get; set; } = "Arial";
    public int CapaTituloTamanho { get; set; } = 72;
    public string CapaTituloCor { get; set; } = "#FFFFFF";
    public string CapaTituloCorFundo { get; set; } = "#00000099";
    public int CapaTituloX { get; set; } = 40;
    public int CapaTituloY { get; set; } = 40;
    public int CapaTituloLarguraMax { get; set; } = 1000;
    public int CapaTituloLinhasMax { get; set; } = 3;
    public string CapaTituloAlinhamento { get; set; } = "center";

    public AlinhamentoVideo Alinhamento { get; set; } = AlinhamentoVideo.Centralizado;
    public bool Ativo { get; set; } = true;

    public Usuario Usuario { get; set; } = null!;
}
