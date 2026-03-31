namespace Pipeline.Application.Common.Interfaces;

public interface IPythonWorkerService
{
    /// <summary>
    /// Abre o browser Playwright (headless=false) para login manual.
    /// O processo fica rodando até detectar login ou timeout de 10 minutos.
    /// </summary>
    Task<int> StartSessionBrowserAsync(string platform, string sessionDir);

    /// <summary>
    /// Executa um script Python com JSON via stdin e retorna stdout.
    /// </summary>
    Task<string> ExecuteWorkerAsync(string scriptPath, string payloadJson, TimeSpan? timeout = null);

    /// <summary>
    /// Interrompe o processo Python pelo PID.
    /// </summary>
    void StopProcess(int pid);
}
