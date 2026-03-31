namespace Worker.Download.Domain.Entities;

public class DownloadJob
{
    public Guid Id { get; set; }
    public string SourceUrl { get; set; } = null!;
    public string OutputPath { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}
