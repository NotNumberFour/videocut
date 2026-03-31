using Pipeline.Application.Common.Interfaces;

namespace Pipeline.Infrastructure.Services;

public class SessionStatusService(string sessionsBasePath) : ISessionStatusService
{
    public bool IsConnected(string sessionDir) =>
        File.Exists(Path.Combine(sessionDir, "connected.json"));

    public void RemoveSession(string sessionDir)
    {
        if (Directory.Exists(sessionDir))
            Directory.Delete(sessionDir, recursive: true);
    }

    public string GetSessionDir(Guid usuarioId, string platform) =>
        Path.Combine(sessionsBasePath, $"user_{usuarioId}", platform);
}
