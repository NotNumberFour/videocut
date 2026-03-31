using Pipeline.Application.Common.Interfaces;
using Pipeline.Domain.Exceptions;

namespace Pipeline.Application.Cortes.Commands;

public record AtualizarCorteCommand(
    Guid CorteId,
    Guid UsuarioId,
    string? Titulo,
    string? Descricao,
    string? Hashtags
);

public class AtualizarCorteHandler(ICorteVideoRepository repo, IVideoFonteRepository videosRepo)
{
    public async Task Handle(AtualizarCorteCommand cmd)
    {
        var corte = await repo.GetByIdAsync(cmd.CorteId)
            ?? throw new NotFoundException("Corte não encontrado.");

        if (corte.VideoFonte.Canal.UsuarioId != cmd.UsuarioId)
            throw new UnauthorizedException("Sem permissão para editar este corte.");

        if (cmd.Titulo != null) corte.Titulo = cmd.Titulo;
        if (cmd.Descricao != null) corte.Descricao = cmd.Descricao;
        if (cmd.Hashtags != null) corte.Hashtags = cmd.Hashtags;

        await repo.UpdateAsync(corte);
    }
}
