using EventMemory.Application.Abstractions;
using Microsoft.Extensions.Options;

namespace EventMemory.Infrastructure.Storage;

public sealed class LocalStorageService : IStorageService
{
    private readonly LocalStorageOptions _options;

    public LocalStorageService(IOptions<LocalStorageOptions> options)
    {
        _options = options.Value;
    }

    public async Task<StoredFile> SaveAsync(string eventSlug, Stream content, string originalFileName, string contentType, CancellationToken cancellationToken = default)
    {
        var extension = Path.GetExtension(originalFileName);
        if (string.IsNullOrWhiteSpace(extension))
        {
            extension = contentType.StartsWith("video/", StringComparison.OrdinalIgnoreCase) ? ".mp4" : ".jpg";
        }

        var safeSlug = SanitizeSegment(eventSlug);
        var fileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var eventDirectory = Path.Combine(RootPath(), safeSlug);
        Directory.CreateDirectory(eventDirectory);

        var fullPath = Path.Combine(eventDirectory, fileName);
        await using var target = File.Create(fullPath);
        await content.CopyToAsync(target, cancellationToken);

        return new StoredFile(fileName, $"{_options.PublicBasePath.TrimEnd('/')}/{safeSlug}/{fileName}", contentType);
    }

    public Task<Stream> OpenReadAsync(string fileUrl, CancellationToken cancellationToken = default)
    {
        var fullPath = GetFullPath(fileUrl);
        Stream stream = File.OpenRead(fullPath);
        return Task.FromResult(stream);
    }

    public Task<bool> DeleteAsync(string fileUrl, CancellationToken cancellationToken = default)
    {
        var fullPath = GetFullPath(fileUrl);
        if (!File.Exists(fullPath))
        {
            return Task.FromResult(false);
        }

        File.Delete(fullPath);
        return Task.FromResult(true);
    }

    private string GetFullPath(string fileUrl)
    {
        var relative = fileUrl.Replace(_options.PublicBasePath, string.Empty, StringComparison.OrdinalIgnoreCase).TrimStart('/', '\\');
        return Path.Combine(RootPath(), relative.Replace('/', Path.DirectorySeparatorChar));
    }

    private string RootPath() =>
        Path.IsPathRooted(_options.RootPath)
            ? _options.RootPath
            : Path.Combine(AppContext.BaseDirectory, _options.RootPath);

    private static string SanitizeSegment(string value)
    {
        var chars = value.Where(c => char.IsLetterOrDigit(c) || c is '-' or '_').ToArray();
        return new string(chars).Trim('-');
    }
}
