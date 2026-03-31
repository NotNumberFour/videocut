using Pipeline.Application.Common.Interfaces;
using Pipeline.Domain.Entities;
using Pipeline.Domain.Enums;

namespace Pipeline.Application.Canais.Commands;

public record AdicionarCanalCommand(
    Guid UsuarioId,
    string YoutubeChannelId,
    string Nome,
    int IntervaloMinutos,
    List<string> PlataformasDestino);

public record CanalDto(Guid Id, string YoutubeChannelId, string Nome, bool Ativo,
    int IntervaloMinutos, List<string> PlataformasDestino);

public class AdicionarCanalHandler(ICanalMonitoradoRepository canalRepo)
{
    public async Task<CanalDto> HandleAsync(AdicionarCanalCommand cmd)
    {
        var plataformas = cmd.PlataformasDestino
            .Select(p => Enum.Parse<Plataforma>(p, ignoreCase: true))
            .ToList();

        var canal = new CanalMonitorado
        {
            UsuarioId = cmd.UsuarioId,
            YoutubeChannelId = cmd.YoutubeChannelId,
            Nome = cmd.Nome,
            IntervaloMinutos = cmd.IntervaloMinutos,
            PlataformasDestino = plataformas,
            Ativo = true
        };

        await canalRepo.AddAsync(canal);
        await canalRepo.SaveChangesAsync();

        return ToDto(canal);
    }

    public static CanalDto ToDto(CanalMonitorado c) => new(
        c.Id, c.YoutubeChannelId, c.Nome, c.Ativo, c.IntervaloMinutos,
        c.PlataformasDestino.Select(p => p.ToString()).ToList());
}
