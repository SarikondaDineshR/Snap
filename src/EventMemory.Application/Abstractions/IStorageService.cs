namespace EventMemory.Application.Abstractions;

public interface IStorageService
{
    Task<StoredFile> SaveAsync(string eventSlug, Stream content, string originalFileName, string contentType, CancellationToken cancellationToken = default);
    Task<Stream> OpenReadAsync(string fileUrl, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string fileUrl, CancellationToken cancellationToken = default);
}

public sealed record StoredFile(string FileName, string FileUrl, string FileType);
