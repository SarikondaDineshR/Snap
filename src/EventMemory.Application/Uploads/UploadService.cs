using EventMemory.Application.Abstractions;
using EventMemory.Domain.Entities;

namespace EventMemory.Application.Uploads;

public sealed class UploadService
{
    private static readonly HashSet<string> AllowedTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg",
        "image/png",
        "image/webp",
        "image/gif",
        "video/mp4",
        "video/quicktime",
        "video/webm"
    };

    private readonly IEventRepository _events;
    private readonly IMemoryUploadRepository _uploads;
    private readonly IStorageService _storage;
    private readonly IFaceRecognitionService _faceRecognition;
    private readonly IAiHighlightService _aiHighlights;

    public UploadService(
        IEventRepository events,
        IMemoryUploadRepository uploads,
        IStorageService storage,
        IFaceRecognitionService faceRecognition,
        IAiHighlightService aiHighlights)
    {
        _events = events;
        _uploads = uploads;
        _storage = storage;
        _faceRecognition = faceRecognition;
        _aiHighlights = aiHighlights;
    }

    public async Task<MemoryUploadResponse> UploadAsync(string slug, UploadMemoryRequest request, CancellationToken cancellationToken = default)
    {
        var eventEntity = await _events.GetBySlugAsync(slug, cancellationToken)
            ?? throw new KeyNotFoundException("Event not found.");

        if (request.Content.Length == 0)
        {
            throw new ArgumentException("Upload file is empty.", nameof(request));
        }

        if (!AllowedTypes.Contains(request.ContentType))
        {
            throw new ArgumentException("Only common image and video formats are supported.", nameof(request));
        }

        var storedFile = await _storage.SaveAsync(eventEntity.Slug, request.Content, request.FileName, request.ContentType, cancellationToken);
        var upload = new MemoryUpload
        {
            EventId = eventEntity.Id,
            FileName = storedFile.FileName,
            FileUrl = storedFile.FileUrl,
            FileType = storedFile.FileType,
            UploadedByName = TrimOptional(request.UploadedByName),
            UploadedByEmailOrPhone = TrimOptional(request.UploadedByEmailOrPhone),
            Status = MemoryUploadStatus.Approved
        };

        await _uploads.AddAsync(upload, cancellationToken);
        await _uploads.SaveChangesAsync(cancellationToken);
        await _faceRecognition.QueueIndexingAsync(eventEntity.Id, upload.Id, cancellationToken);
        await _aiHighlights.QueueHighlightAnalysisAsync(eventEntity.Id, upload.Id, cancellationToken);

        return MemoryUploadResponse.FromEntity(upload);
    }

    public async Task<IReadOnlyList<MemoryUploadResponse>> ListAsync(string slug, bool hostView = false, CancellationToken cancellationToken = default)
    {
        var eventEntity = await _events.GetBySlugAsync(slug, cancellationToken)
            ?? throw new KeyNotFoundException("Event not found.");

        var uploads = await _uploads.ListByEventAsync(eventEntity.Id, includeHidden: hostView, includeDeleted: hostView, cancellationToken);
        return uploads.Select(MemoryUploadResponse.FromEntity).ToList();
    }

    public async Task<int> CountGuestsAsync(string slug, CancellationToken cancellationToken = default)
    {
        var eventEntity = await _events.GetBySlugAsync(slug, cancellationToken)
            ?? throw new KeyNotFoundException("Event not found.");

        return await _uploads.CountGuestsAsync(eventEntity.Id, cancellationToken);
    }

    public async Task<MemoryUploadResponse> UpdateStatusAsync(Guid id, MemoryUploadStatus status, CancellationToken cancellationToken = default)
    {
        var upload = await _uploads.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException("Upload not found.");

        upload.Status = status;
        await _uploads.SaveChangesAsync(cancellationToken);
        return MemoryUploadResponse.FromEntity(upload);
    }

    public async Task<MemoryUploadResponse> UpdateGuestInfoAsync(Guid id, UpdateGuestInfoRequest request, CancellationToken cancellationToken = default)
    {
        var upload = await _uploads.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException("Upload not found.");

        upload.UploadedByName = TrimOptional(request.UploadedByName);
        upload.UploadedByEmailOrPhone = TrimOptional(request.UploadedByEmailOrPhone);
        await _uploads.SaveChangesAsync(cancellationToken);
        return MemoryUploadResponse.FromEntity(upload);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var upload = await _uploads.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException("Upload not found.");

        upload.Status = MemoryUploadStatus.Deleted;
        await _uploads.SaveChangesAsync(cancellationToken);
        await _storage.DeleteAsync(upload.FileUrl, cancellationToken);
    }

    private static string? TrimOptional(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
