namespace Pipeline.Application.Common.Interfaces;

public interface ISessionStatusService
{
    /// <summary>Verifica se connected.json existe no sessionDir.</summary>
    bool IsConnected(string sessionDir);

    /// <summary>Remove a sessão salva (desconectar).</summary>
    void RemoveSession(string sessionDir);

    /// <summary>Retorna o caminho padrão do sessionDir para um usuário e plataforma.</summary>
    string GetSessionDir(Guid usuarioId, string platform);
}
