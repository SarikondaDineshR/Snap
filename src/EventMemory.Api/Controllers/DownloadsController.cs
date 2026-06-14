using EventMemory.Application.Abstractions;
using EventMemory.Application.Events;
using EventMemory.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace EventMemory.Api.Controllers;

[ApiController]
public sealed class DownloadsController : ControllerBase
{
    private readonly EventService _events;
    private readonly IMemoryUploadRepository _uploads;
    private readonly IStorageService _storage;
    private readonly IZipDownloadService _zipDownloads;

    public DownloadsController(EventService events, IMemoryUploadRepository uploads, IStorageService storage, IZipDownloadService zipDownloads)
    {
        _events = events;
        _uploads = uploads;
        _storage = storage;
        _zipDownloads = zipDownloads;
    }

    [HttpGet("api/events/{slug}/downloads/all")]
    public async Task<IActionResult> DownloadAll(string slug, CancellationToken cancellationToken)
    {
        var eventResponse = await _events.GetBySlugAsync(slug, cancellationToken);
        if (eventResponse is null)
        {
            return NotFound();
        }

        var uploads = await _uploads.ListByEventAsync(eventResponse.Id, cancellationToken: cancellationToken);
        var bytes = await _zipDownloads.CreateAlbumZipAsync(uploads, cancellationToken);
        return File(bytes, "application/zip", $"{eventResponse.Slug}-album.zip");
    }

    [HttpGet("api/uploads/{id:guid}/download")]
    public async Task<IActionResult> Download(Guid id, CancellationToken cancellationToken)
    {
        var upload = await _uploads.GetByIdAsync(id, cancellationToken);
        if (upload is null || upload.Status == MemoryUploadStatus.Deleted)
        {
            return NotFound();
        }

        var stream = await _storage.OpenReadAsync(upload.FileUrl, cancellationToken);
        return File(stream, upload.FileType, upload.FileName);
    }
}
