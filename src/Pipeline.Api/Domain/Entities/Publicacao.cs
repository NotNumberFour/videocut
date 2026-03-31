using Pipeline.Domain.Enums;

namespace Pipeline.Domain.Entities;

public class Publicacao : BaseEntity
{
    public Guid CorteId { get; set; }
    public Plataforma Plataforma { get; set; }
    public StatusPublicacao Status { get; set; } = StatusPublicacao.Pendente;
    public DateTime? PublicadoEm { get; set; }
    public string? UrlPublicada { get; set; }
    public string? ErroMensagem { get; set; }
    public int Tentativas { get; set; } = 0;

    public CorteVideo Corte { get; set; } = null!;
}
