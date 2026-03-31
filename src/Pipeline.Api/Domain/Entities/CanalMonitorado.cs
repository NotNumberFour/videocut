using Pipeline.Domain.Enums;

namespace Pipeline.Domain.Entities;

public class CanalMonitorado : BaseEntity
{
    public Guid UsuarioId { get; set; }
    public string YoutubeChannelId { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public bool Ativo { get; set; } = true;
    public int IntervaloMinutos { get; set; } = 60;
    public List<Plataforma> PlataformasDestino { get; set; } = [];

    public Usuario Usuario { get; set; } = null!;
    public ICollection<VideoFonte> Videos { get; set; } = [];
}
