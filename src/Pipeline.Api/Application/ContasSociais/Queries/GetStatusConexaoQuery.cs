using Pipeline.Application.Common.Interfaces;
using Pipeline.Domain.Enums;
using Pipeline.Domain.Exceptions;

namespace Pipeline.Application.ContasSociais.Queries;

public record StatusConexaoDto(string Status, DateTime? ConectadoEm);

public record GetStatusConexaoQuery(Guid UsuarioId, string Platform);

public class GetStatusConexaoHandler(
    IContaSocialRepository contaRepo,
    ISessionStatusService sessionService)
{
    public async Task<StatusConexaoDto> HandleAsync(GetStatusConexaoQuery query)
    {
        var plataforma = Enum.Parse<Plataforma>(query.Platform, ignoreCase: true);
        var conta = await contaRepo.GetByUsuarioPlataformaAsync(query.UsuarioId, plataforma);

        if (conta is null)
            return new StatusConexaoDto("desconectado", null);

        // Se está conectando, verifica se o arquivo connected.json já existe
        if (conta.Status == StatusContaSocial.Conectando && sessionService.IsConnected(conta.SessionDir))
        {
            conta.Status = StatusContaSocial.Conectado;
            conta.ConectadoEm = DateTime.UtcNow;
            await contaRepo.SaveChangesAsync();
        }

        return new StatusConexaoDto(conta.Status.ToString().ToLower(), conta.ConectadoEm);
    }
}
