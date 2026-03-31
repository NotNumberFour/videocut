namespace Worker.Download.Domain.Entities;

public class TranscribeJob
{
    public Guid Id { get; set; }
    public Guid DownloadJobId { get; set; }
    public string FilePath { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}
