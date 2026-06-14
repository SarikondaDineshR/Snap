namespace EventMemory.Application.Abstractions;

public interface IFaceRecognitionService
{
    Task QueueIndexingAsync(Guid eventId, Guid memoryUploadId, CancellationToken cancellationToken = default);
}
