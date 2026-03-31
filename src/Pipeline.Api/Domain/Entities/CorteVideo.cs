using Pipeline.Domain.Enums;

namespace Pipeline.Domain.Entities;

public class CorteVideo : BaseEntity
{
    public Guid VideoFonteId { get; set; }
    public Plataforma Plataforma { get; set; }
    public int InicioSegundos { get; set; }
    public int FimSegundos { get; set; }
    public string? ArquivoPath { get; set; }
    public string? ThumbnailPath { get; set; }
    public string? Titulo { get; set; }
    public string? Descricao { get; set; }
    public string? Hashtags { get; set; }
    public StatusVideo Status { get; set; } = StatusVideo.Detectado;

    public VideoFonte VideoFonte { get; set; } = null!;
    public ICollection<Publicacao> Publicacoes { get; set; } = [];
}
