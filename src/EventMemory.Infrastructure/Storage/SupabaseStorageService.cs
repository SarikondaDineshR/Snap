using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using EventMemory.Application.Abstractions;
using Microsoft.Extensions.Options;

namespace EventMemory.Infrastructure.Storage;

public sealed class SupabaseStorageService : IStorageService, IDisposable
{
    private readonly SupabaseStorageOptions _options;
    private readonly HttpClient _httpClient;

    public SupabaseStorageService(IOptions<SupabaseStorageOptions> options)
    {
        _options = options.Value;
        ValidateOptions(_options);

        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(_options.Url.TrimEnd('/') + "/")
        };
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _options.ServiceRoleKey);
        _httpClient.DefaultRequestHeaders.Add("apikey", _options.ServiceRoleKey);
    }

    public async Task<StoredFile> SaveAsync(string eventSlug, Stream content, string originalFileName, string contentType, CancellationToken cancellationToken = default)
    {
        var objectPath = SupabaseObjectPathBuilder.Build(eventSlug, DateTimeOffset.UtcNow, Guid.NewGuid(), originalFileName);
        using var request = new HttpRequestMessage(HttpMethod.Post, StorageObjectPath(objectPath));
        request.Headers.Add("x-upsert", "false");
        request.Content = new StreamContent(content);
        request.Content.Headers.ContentType = new MediaTypeHeaderValue(contentType);

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"Supabase Storage upload failed for '{objectPath}'. Status {(int)response.StatusCode}: {await response.Content.ReadAsStringAsync(cancellationToken)}");
        }

        var fileUrl = _options.StorageBucketIsPublic
            ? PublicUrl(objectPath)
            : await CreateSignedUrlAsync(objectPath, cancellationToken);

        return new StoredFile(Path.GetFileName(objectPath), fileUrl, contentType);
    }

    public async Task<Stream> OpenReadAsync(string fileUrl, CancellationToken cancellationToken = default)
    {
        var objectPath = ExtractObjectPath(fileUrl);
        using var response = await _httpClient.GetAsync(StorageObjectPath(objectPath), cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            throw new FileNotFoundException($"Supabase Storage file could not be read: '{objectPath}'. Status {(int)response.StatusCode}: {await response.Content.ReadAsStringAsync(cancellationToken)}");
        }

        var bytes = await response.Content.ReadAsByteArrayAsync(cancellationToken);
        return new MemoryStream(bytes);
    }

    public async Task<bool> DeleteAsync(string fileUrl, CancellationToken cancellationToken = default)
    {
        var objectPath = ExtractObjectPath(fileUrl);
        using var request = new HttpRequestMessage(HttpMethod.Delete, $"storage/v1/object/{Uri.EscapeDataString(_options.StorageBucket)}")
        {
            Content = JsonContent.Create(new DeleteObjectsRequest([objectPath]))
        };

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        if (response.IsSuccessStatusCode)
        {
            return true;
        }

        throw new InvalidOperationException($"Supabase Storage delete failed for '{objectPath}'. Status {(int)response.StatusCode}: {await response.Content.ReadAsStringAsync(cancellationToken)}");
    }

    public void Dispose()
    {
        _httpClient.Dispose();
    }

    private async Task<string> CreateSignedUrlAsync(string objectPath, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.PostAsJsonAsync(
            $"storage/v1/object/sign/{Uri.EscapeDataString(_options.StorageBucket)}/{EscapePath(objectPath)}",
            new SignedUrlRequest(_options.SignedUrlExpiresInSeconds),
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"Supabase signed URL creation failed for '{objectPath}'. Status {(int)response.StatusCode}: {await response.Content.ReadAsStringAsync(cancellationToken)}");
        }

        var result = await response.Content.ReadFromJsonAsync<SignedUrlResponse>(cancellationToken);
        if (string.IsNullOrWhiteSpace(result?.SignedUrl))
        {
            throw new InvalidOperationException($"Supabase signed URL response did not include a signed URL for '{objectPath}'.");
        }

        return AbsoluteUrl(result.SignedUrl);
    }

    private string ExtractObjectPath(string fileUrl)
    {
        var publicPrefix = PublicUrlPrefix();
        if (fileUrl.StartsWith(publicPrefix, StringComparison.OrdinalIgnoreCase))
        {
            return Uri.UnescapeDataString(fileUrl[publicPrefix.Length..].TrimStart('/'));
        }

        if (Uri.TryCreate(fileUrl, UriKind.Absolute, out var uri))
        {
            var publicMarker = $"/storage/v1/object/public/{_options.StorageBucket}/";
            var signedMarker = $"/storage/v1/object/sign/{_options.StorageBucket}/";
            var path = uri.AbsolutePath;

            var markerIndex = path.IndexOf(publicMarker, StringComparison.OrdinalIgnoreCase);
            if (markerIndex >= 0)
            {
                return Uri.UnescapeDataString(path[(markerIndex + publicMarker.Length)..]);
            }

            markerIndex = path.IndexOf(signedMarker, StringComparison.OrdinalIgnoreCase);
            if (markerIndex >= 0)
            {
                return Uri.UnescapeDataString(path[(markerIndex + signedMarker.Length)..]);
            }
        }

        if (fileUrl.StartsWith("events/", StringComparison.OrdinalIgnoreCase))
        {
            return fileUrl;
        }

        throw new InvalidOperationException($"Could not determine Supabase object path from stored file URL '{fileUrl}'.");
    }

    private string PublicUrl(string objectPath) => $"{PublicUrlPrefix()}/{EscapePath(objectPath)}";

    private string PublicUrlPrefix() =>
        $"{_options.Url.TrimEnd('/')}/storage/v1/object/public/{Uri.EscapeDataString(_options.StorageBucket)}";

    private string StorageObjectPath(string objectPath) =>
        $"storage/v1/object/{Uri.EscapeDataString(_options.StorageBucket)}/{EscapePath(objectPath)}";

    private string AbsoluteUrl(string url) =>
        Uri.TryCreate(url, UriKind.Absolute, out _) ? url : $"{_options.Url.TrimEnd('/')}/{url.TrimStart('/')}";

    private static string EscapePath(string objectPath) =>
        string.Join('/', objectPath.Split('/').Select(Uri.EscapeDataString));

    private static void ValidateOptions(SupabaseStorageOptions options)
    {
        var missing = new List<string>();
        if (string.IsNullOrWhiteSpace(options.Url)) missing.Add("Supabase__Url");
        if (string.IsNullOrWhiteSpace(options.ServiceRoleKey)) missing.Add("Supabase__ServiceRoleKey");
        if (string.IsNullOrWhiteSpace(options.StorageBucket)) missing.Add("Supabase__StorageBucket");

        if (missing.Count > 0)
        {
            throw new InvalidOperationException($"Supabase storage is enabled but missing required configuration: {string.Join(", ", missing)}. Set Storage__Provider=Supabase and provide the Supabase project URL, service role key, and storage bucket.");
        }

        if (!Uri.TryCreate(options.Url, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https"))
        {
            throw new InvalidOperationException("Supabase__Url must be an absolute URL like https://your-project.supabase.co.");
        }
    }

    private sealed record SignedUrlRequest([property: JsonPropertyName("expiresIn")] int ExpiresIn);
    private sealed record SignedUrlResponse([property: JsonPropertyName("signedURL")] string? SignedUrl);
    private sealed record DeleteObjectsRequest([property: JsonPropertyName("prefixes")] IReadOnlyList<string> Prefixes);
}
