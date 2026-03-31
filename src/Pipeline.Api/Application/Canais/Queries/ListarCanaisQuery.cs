using Pipeline.Application.Common.Interfaces;
using Pipeline.Application.Canais.Commands;

namespace Pipeline.Application.Canais.Queries;

public record ListarCanaisQuery(Guid UsuarioId);

public class ListarCanaisHandler(ICanalMonitoradoRepository canalRepo)
{
    public async Task<IEnumerable<CanalDto>> HandleAsync(ListarCanaisQuery query)
    {
        var canais = await canalRepo.ListByUsuarioAsync(query.UsuarioId);
        return canais.Select(AdicionarCanalHandler.ToDto);
    }
}
