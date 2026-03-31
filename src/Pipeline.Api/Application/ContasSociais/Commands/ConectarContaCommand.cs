using Pipeline.Application.Common.Interfaces;
using Pipeline.Domain.Entities;
using Pipeline.Domain.Enums;

namespace Pipeline.Application.ContasSociais.Commands;

public record ConectarContaCommand(Guid UsuarioId, string Platform);

public record ConectarContaResult(Guid ContaId, string Status, string SessionDir);

public class ConectarContaHandler(
    IContaSocialRepository contaRepo,
    IPythonWorkerService pythonWorker,
    ISessionStatusService sessionService)
{
    public async Task<ConectarContaResult> HandleAsync(ConectarContaCommand cmd)
    {
        var plataforma = Enum.Parse<Plataforma>(cmd.Platform, ignoreCase: true);
        var sessionDir = sessionService.GetSessionDir(cmd.UsuarioId, cmd.Platform.ToLower());

        var conta = await contaRepo.GetByUsuarioPlataformaAsync(cmd.UsuarioId, plataforma);
        if (conta is null)
        {
            conta = new ContaSocial
            {
                UsuarioId = cmd.UsuarioId,
                Plataforma = plataforma,
                SessionDir = sessionDir,
                Status = StatusContaSocial.Conectando
            };
            await contaRepo.AddAsync(conta);
        }
        else
        {
            conta.Status = StatusContaSocial.Conectando;
            conta.SessionDir = sessionDir;
        }

        await contaRepo.SaveChangesAsync();

        // Inicia o browser Playwright em background (processo Python)
        _ = pythonWorker.StartSessionBrowserAsync(cmd.Platform.ToLower(), sessionDir);

        return new ConectarContaResult(conta.Id, "browser_opened", sessionDir);
    }
}
