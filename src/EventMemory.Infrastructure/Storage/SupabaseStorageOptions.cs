namespace EventMemory.Infrastructure.Storage;

public sealed class SupabaseStorageOptions
{
    public string Url { get; set; } = string.Empty;
    public string ServiceRoleKey { get; set; } = string.Empty;
    public string StorageBucket { get; set; } = string.Empty;
    public bool StorageBucketIsPublic { get; set; } = true;
    public int SignedUrlExpiresInSeconds { get; set; } = 60 * 60 * 24 * 7;
}
