using EventMemory.Domain.Entities;

namespace EventMemory.Application.Abstractions;

public interface IZipDownloadService
{
    Task<byte[]> CreateAlbumZipAsync(IEnumerable<MemoryUpload> uploads, CancellationToken cancellationToken = default);
}
