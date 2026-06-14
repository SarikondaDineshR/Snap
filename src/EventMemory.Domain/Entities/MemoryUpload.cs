namespace EventMemory.Domain.Entities;

public sealed class MemoryUpload
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EventId { get; set; }
    public Event? Event { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FileUrl { get; set; } = string.Empty;
    public string FileType { get; set; } = string.Empty;
    public string? UploadedByName { get; set; }
    public string? UploadedByEmailOrPhone { get; set; }
    public MemoryUploadStatus Status { get; set; } = MemoryUploadStatus.Approved;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
