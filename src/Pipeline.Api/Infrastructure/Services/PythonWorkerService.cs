using System.Diagnostics;
using Pipeline.Application.Common.Interfaces;

namespace Pipeline.Infrastructure.Services;

public class PythonWorkerService(string workersPath, string videosPath) : IPythonWorkerService
{
    private readonly string _workersPath = workersPath;
    private readonly string _videosPath = videosPath;

    // Retorna o caminho do python.exe dentro do .venv do worker
    private string VenvPython(string workerFolder) =>
        Path.Combine(_workersPath, workerFolder, ".venv", "Scripts", "python.exe");

    public Task<int> StartSessionBrowserAsync(string platform, string sessionDir)
    {
        var scriptPath = Path.Combine(workersPath, "sessions", "open_browser.py");

        var psi = new ProcessStartInfo
        {
            FileName = VenvPython("sessions"),
            Arguments = $"\"{scriptPath}\" --platform {platform} --session-dir \"{sessionDir}\"",
            UseShellExecute = false,
            RedirectStandardOutput = false,
            RedirectStandardError = false,
            CreateNoWindow = false  // Mostra a janela do terminal Python no Windows
        };

        var process = Process.Start(psi)
            ?? throw new InvalidOperationException("Não foi possível iniciar o processo Python.");

        return Task.FromResult(process.Id);
    }

    public void StopProcess(int pid)
    {
        try
        {
            var process = Process.GetProcessById(pid);
            process.Kill(entireProcessTree: true);
        }
        catch (ArgumentException)
        {
            // Processo já encerrou — ignorar
        }
    }

    public async Task<string> ExecuteWorkerAsync(string scriptPath, string payloadJson, TimeSpan? timeout = null)
    {
        var pythonExe = Environment.GetEnvironmentVariable("PYTHON_EXECUTABLE") ?? "python";
        var pi = new ProcessStartInfo
        {
            FileName = pythonExe,
            Arguments = $"\"{scriptPath}\"",
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var process = Process.Start(pi) ?? throw new InvalidOperationException("Não foi possível iniciar processo Python.");

        await process.StandardInput.WriteAsync(payloadJson);
        process.StandardInput.Close();

        var outputTask = process.StandardOutput.ReadToEndAsync();
        var errorTask = process.StandardError.ReadToEndAsync();

        var waitTask = Task.Run(() => process.WaitForExit(timeout ?? TimeSpan.FromMinutes(10)));
        if (!await waitTask)
        {
            process.Kill(entireProcessTree: true);
            throw new TimeoutException($"Worker Python timeout após {timeout ?? TimeSpan.FromMinutes(10)}.");
        }

        var output = await outputTask;
        var error = await errorTask;

        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException($"Worker Python retornou código {process.ExitCode}. stderr: {error}");
        }

        return output;
    }
}
