using EventMemory.Domain.Entities;

namespace EventMemory.Application.Uploads;

public sealed record UploadMemoryRequest(
    Stream Content,
    string FileName,
    string ContentType,
    string? UploadedByName,
    string? UploadedByEmailOrPhone);

public sealed record UpdateGuestInfoRequest(string? UploadedByName, string? UploadedByEmailOrPhone);

public sealed record MemoryUploadResponse(
    Guid Id,
    string FileName,
    string FileUrl,
    string FileType,
    string? UploadedByName,
    string? UploadedByEmailOrPhone,
    string Status,
    DateTimeOffset CreatedAt)
{
    public static MemoryUploadResponse FromEntity(MemoryUpload upload) =>
        new(upload.Id, upload.FileName, upload.FileUrl, upload.FileType, upload.UploadedByName, upload.UploadedByEmailOrPhone, upload.Status.ToString(), upload.CreatedAt);
}
