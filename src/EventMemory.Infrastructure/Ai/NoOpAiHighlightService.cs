using EventMemory.Application.Abstractions;

namespace EventMemory.Infrastructure.Ai;

public sealed class NoOpAiHighlightService : IAiHighlightService
{
    public Task QueueHighlightAnalysisAsync(Guid eventId, Guid memoryUploadId, CancellationToken cancellationToken = default) =>
        Task.CompletedTask;
}
