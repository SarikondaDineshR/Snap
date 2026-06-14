namespace EventMemory.Domain.Entities;

public sealed class Event
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string HostName { get; set; } = string.Empty;
    public DateOnly EventDate { get; set; }
    public string Location { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public ICollection<MemoryUpload> Uploads { get; set; } = new List<MemoryUpload>();
    public ICollection<GuestWish> Wishes { get; set; } = new List<GuestWish>();
}
