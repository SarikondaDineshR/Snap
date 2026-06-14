using EventMemory.Application.Abstractions;
using Microsoft.Extensions.Options;

namespace EventMemory.Infrastructure.Storage;

public sealed class CloudStorageService : IStorageService
{
    private readonly CloudStorageOptions _options;

    public CloudStorageService(IOptions<CloudStorageOptions> options)
    {
        _options = options.Value;
    }

    public Task<StoredFile> SaveAsync(string eventSlug, Stream content, string originalFileName, string contentType, CancellationToken cancellationToken = default)
    {
        throw NotReady();
    }

    public Task<Stream> OpenReadAsync(string fileUrl, CancellationToken cancellationToken = default)
    {
        throw NotReady();
    }

    public Task<bool> DeleteAsync(string fileUrl, CancellationToken cancellationToken = default)
    {
        throw NotReady();
    }

    private NotSupportedException NotReady() =>
        new($"Cloud storage provider '{_options.Provider}' is configured but not implemented yet. Use Storage__Provider=Local for MVP hosted testing, or implement this provider for durable production uploads.");
}
