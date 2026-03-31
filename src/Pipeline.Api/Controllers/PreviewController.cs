using System.Diagnostics;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pipeline.Application.Common.Interfaces;

namespace Pipeline.Api.Controllers;

public class ProcessVideoRequest
{
    public string Url { get; set; } = null!;
    public string? VideoId { get; set; }
    public string[]? Platforms { get; set; }
}

[ApiController]
[Route("api/preview")]
[AllowAnonymous]
public class PreviewController(IPythonWorkerService pythonWorkerService) : ControllerBase
{
    [HttpPost("processar-video")]
    public async Task<IActionResult> ProcessarVideo([FromBody] ProcessVideoRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Url))
            return BadRequest(new { error = "url é obrigatório" });

        var videoId = request.VideoId ?? Guid.NewGuid().ToString("N");
        var platforms = request.Platforms ?? new[] { "tiktok", "instagram", "youtube" };

        var baseDir = Path.Combine(Path.GetTempPath(), "videocut_preview", videoId);
        Directory.CreateDirectory(baseDir);

        try
        {
            // 1) Download
            var downloadPayload = JsonSerializer.Serialize(new
            {
                url = request.Url,
                output_dir = Path.Combine(baseDir, "download"),
                video_id = videoId
            });

            var downloadScript = Path.Combine(AppContext.BaseDirectory, "../../../..", "workers", "download", "download.py");
            var downloadResultJson = await pythonWorkerService.ExecuteWorkerAsync(Path.GetFullPath(downloadScript), downloadPayload);
            using var downloadJson = JsonDocument.Parse(downloadResultJson);
            var videoPath = downloadJson.RootElement.GetProperty("file_path").GetString();

            // 2) Transcribe
            var transcribePayload = JsonSerializer.Serialize(new
            {
                audio_path = videoPath,
                output_dir = Path.Combine(baseDir, "transcribe"),
                language = "pt",
                model = Environment.GetEnvironmentVariable("WHISPER_MODEL") ?? "small"
            });
            var transcribeScript = Path.Combine(AppContext.BaseDirectory, "../../../..", "workers", "transcribe", "transcribe.py");
            var transcribeResultJson = await pythonWorkerService.ExecuteWorkerAsync(Path.GetFullPath(transcribeScript), transcribePayload);
            using var transcribeJson = JsonDocument.Parse(transcribeResultJson);

            var segments = transcribeJson.RootElement.GetProperty("segments").GetRawText();
            var segmentsObject = JsonSerializer.Deserialize<object[]>(segments) ?? Array.Empty<object>();

            // 3) Análise de cortes
            var analysisPayload = JsonSerializer.Serialize(new
            {
                video_id = videoId,
                title = downloadJson.RootElement.GetProperty("title").GetString(),
                duration = downloadJson.RootElement.GetProperty("duration").GetInt32(),
                language = "pt-BR",
                segments = segmentsObject,
                platforms = platforms
            });
            var analysisScript = Path.Combine(AppContext.BaseDirectory, "../../../..", "workers", "analysis_cortes_ollama", "analysis_cortes_ollama.py");
            var analysisResultJson = await pythonWorkerService.ExecuteWorkerAsync(Path.GetFullPath(analysisScript), analysisPayload);
            using var analysisJson = JsonDocument.Parse(analysisResultJson);

            // 4) Render
            var cutsJson = analysisJson.RootElement.GetProperty("cuts").ToString();
            var cutsObject = JsonSerializer.Deserialize<object[]>(cutsJson) ?? Array.Empty<object>();
            var renderPayload = JsonSerializer.Serialize(new
            {
                video_path = videoPath,
                cuts = cutsObject,
                output_dir = Path.Combine(baseDir, "render")
            });
            var renderScript = Path.Combine(AppContext.BaseDirectory, "../../../..", "workers", "render", "render.py");
            var renderResultJson = await pythonWorkerService.ExecuteWorkerAsync(Path.GetFullPath(renderScript), renderPayload);
            using var renderJson = JsonDocument.Parse(renderResultJson);

            return Ok(new
            {
                status = "ok",
                video_id = videoId,
                download = JsonSerializer.Deserialize<object>(downloadResultJson),
                transcribe = JsonSerializer.Deserialize<object>(transcribeResultJson),
                analysis = JsonSerializer.Deserialize<object>(analysisResultJson),
                render = JsonSerializer.Deserialize<object>(renderResultJson)
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message, stackTrace = ex.StackTrace });
        }
    }
}
