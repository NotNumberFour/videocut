using Pipeline.Application.Common.Interfaces;
using Pipeline.Domain.Enums;
using Pipeline.Domain.Exceptions;

namespace Pipeline.Application.ContasSociais.Commands;

public record DesconectarContaCommand(Guid UsuarioId, Guid ContaId);

public class DesconectarContaHandler(
    IContaSocialRepository contaRepo,
    ISessionStatusService sessionService)
{
    public async Task HandleAsync(DesconectarContaCommand cmd)
    {
        var conta = await contaRepo.GetByIdAsync(cmd.ContaId)
            ?? throw new ContaSocialNaoEncontradaException();

        if (conta.UsuarioId != cmd.UsuarioId)
            throw new ContaSocialNaoEncontradaException();

        sessionService.RemoveSession(conta.SessionDir);
        conta.Status = StatusContaSocial.Desconectado;
        conta.ConectadoEm = null;
        await contaRepo.SaveChangesAsync();
    }
}
