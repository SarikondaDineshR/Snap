namespace EventMemory.Infrastructure.Storage;

public sealed class CloudStorageOptions
{
    public string Provider { get; set; } = "Placeholder";
    public string BucketName { get; set; } = string.Empty;
    public string PublicBaseUrl { get; set; } = string.Empty;
    public string ConnectionString { get; set; } = string.Empty;
}
