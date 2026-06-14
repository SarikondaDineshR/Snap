using System.IO.Compression;
using EventMemory.Application.Abstractions;
using EventMemory.Domain.Entities;

namespace EventMemory.Infrastructure.Downloads;

public sealed class ZipDownloadService : IZipDownloadService
{
    private readonly IStorageService _storage;

    public ZipDownloadService(IStorageService storage)
    {
        _storage = storage;
    }

    public async Task<byte[]> CreateAlbumZipAsync(IEnumerable<MemoryUpload> uploads, CancellationToken cancellationToken = default)
    {
        using var output = new MemoryStream();
        using (var archive = new ZipArchive(output, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var upload in uploads.Where(u => u.Status == MemoryUploadStatus.Approved))
            {
                var entry = archive.CreateEntry(upload.FileName, CompressionLevel.Fastest);
                await using var entryStream = entry.Open();
                await using var fileStream = await _storage.OpenReadAsync(upload.FileUrl, cancellationToken);
                await fileStream.CopyToAsync(entryStream, cancellationToken);
            }
        }

        return output.ToArray();
    }
}
