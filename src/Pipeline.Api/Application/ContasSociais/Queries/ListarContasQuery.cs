using Pipeline.Application.Common.Interfaces;
using Pipeline.Domain.Enums;

namespace Pipeline.Application.ContasSociais.Queries;

public record ContaSocialDto(
    Guid Id,
    string Plataforma,
    string NomeExibicao,
    string Status,
    DateTime? ConectadoEm);

public record ListarContasQuery(Guid UsuarioId);

public class ListarContasHandler(IContaSocialRepository contaRepo)
{
    public async Task<IEnumerable<ContaSocialDto>> HandleAsync(ListarContasQuery query)
    {
        var contas = await contaRepo.ListByUsuarioAsync(query.UsuarioId);
        return contas.Select(c => new ContaSocialDto(
            c.Id,
            c.Plataforma.ToString(),
            c.NomeExibicao,
            c.Status.ToString(),
            c.ConectadoEm));
    }
}
