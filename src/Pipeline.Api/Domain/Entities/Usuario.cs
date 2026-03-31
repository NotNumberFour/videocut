namespace Pipeline.Domain.Entities;

public class Usuario : BaseEntity
{
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty;

    public ICollection<ContaSocial> ContasSociais { get; set; } = [];
    public ICollection<CanalMonitorado> CanaisMonitorados { get; set; } = [];
}
