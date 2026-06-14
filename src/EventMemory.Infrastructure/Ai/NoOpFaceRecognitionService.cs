using EventMemory.Application.Abstractions;

namespace EventMemory.Infrastructure.Ai;

public sealed class NoOpFaceRecognitionService : IFaceRecognitionService
{
    public Task QueueIndexingAsync(Guid eventId, Guid memoryUploadId, CancellationToken cancellationToken = default) =>
        Task.CompletedTask;
}
