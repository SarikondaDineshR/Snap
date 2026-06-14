namespace EventMemory.Infrastructure.Storage;

public sealed class LocalStorageOptions
{
    public string RootPath { get; set; } = "wwwroot/uploads";
    public string PublicBasePath { get; set; } = "/uploads";
}
