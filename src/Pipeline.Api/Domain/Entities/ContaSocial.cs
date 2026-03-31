using Pipeline.Domain.Enums;

namespace Pipeline.Domain.Entities;

public class ContaSocial : BaseEntity
{
    public Guid UsuarioId { get; set; }
    public Plataforma Plataforma { get; set; }
    public string NomeExibicao { get; set; } = string.Empty;
    public string SessionDir { get; set; } = string.Empty;
    public StatusContaSocial Status { get; set; } = StatusContaSocial.Desconectado;
    public DateTime? ConectadoEm { get; set; }

    public Usuario Usuario { get; set; } = null!;
}
