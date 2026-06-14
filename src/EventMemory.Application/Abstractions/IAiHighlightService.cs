namespace EventMemory.Application.Abstractions;

public interface IAiHighlightService
{
    Task QueueHighlightAnalysisAsync(Guid eventId, Guid memoryUploadId, CancellationToken cancellationToken = default);
}
