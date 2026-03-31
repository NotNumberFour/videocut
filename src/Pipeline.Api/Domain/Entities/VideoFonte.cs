using Pipeline.Domain.Enums;

namespace Pipeline.Domain.Entities;

public class VideoFonte : BaseEntity
{
    public Guid CanalId { get; set; }
    public string YoutubeVideoId { get; set; } = string.Empty;
    public string Titulo { get; set; } = string.Empty;
    public int DuracaoSegundos { get; set; }
    public string? ArquivoPath { get; set; }
    public StatusVideo Status { get; set; } = StatusVideo.Detectado;
    public DateTime? BaixadoEm { get; set; }
    public string? ErroMensagem { get; set; }

    public CanalMonitorado Canal { get; set; } = null!;
    public ICollection<CorteVideo> Cortes { get; set; } = [];
}
