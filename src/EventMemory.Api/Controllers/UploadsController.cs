using EventMemory.Application.Uploads;
using EventMemory.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace EventMemory.Api.Controllers;

[ApiController]
public sealed class UploadsController : ControllerBase
{
    private readonly UploadService _uploads;

    public UploadsController(UploadService uploads)
    {
        _uploads = uploads;
    }

    [HttpPost("api/events/{slug}/uploads")]
    [RequestSizeLimit(200_000_000)]
    public async Task<ActionResult<MemoryUploadResponse>> Upload(string slug, IFormFile file, [FromForm] string? uploadedByName, [FromForm] string? uploadedByEmailOrPhone, CancellationToken cancellationToken)
    {
        if (file.Length == 0)
        {
            return ValidationProblem("A file is required.");
        }

        try
        {
            await using var stream = file.OpenReadStream();
            var result = await _uploads.UploadAsync(
                slug,
                new UploadMemoryRequest(stream, file.FileName, file.ContentType, uploadedByName, uploadedByEmailOrPhone),
                cancellationToken);
            return Created($"/api/uploads/{result.Id}/download", result);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (ArgumentException ex)
        {
            return ValidationProblem(ex.Message);
        }
    }

    [HttpGet("api/events/{slug}/uploads")]
    public async Task<ActionResult<IReadOnlyList<MemoryUploadResponse>>> List(string slug, [FromQuery] bool hostView = false, CancellationToken cancellationToken = default)
    {
        try
        {
            return Ok(await _uploads.ListAsync(slug, hostView, cancellationToken));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpGet("api/events/{slug}/uploads/stats")]
    public async Task<ActionResult<UploadStatsResponse>> Stats(string slug, CancellationToken cancellationToken)
    {
        try
        {
            var uploads = await _uploads.ListAsync(slug, hostView: true, cancellationToken);
            var guests = await _uploads.CountGuestsAsync(slug, cancellationToken);
            return Ok(new UploadStatsResponse(uploads.Count(u => u.Status != MemoryUploadStatus.Deleted.ToString()), guests));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPatch("api/uploads/{id:guid}/status")]
    public async Task<ActionResult<MemoryUploadResponse>> UpdateStatus(Guid id, UpdateUploadStatusRequest request, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await _uploads.UpdateStatusAsync(id, request.Status, cancellationToken));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPatch("api/uploads/{id:guid}/guest-info")]
    public async Task<ActionResult<MemoryUploadResponse>> UpdateGuestInfo(Guid id, UpdateGuestInfoRequest request, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await _uploads.UpdateGuestInfoAsync(id, request, cancellationToken));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("api/uploads/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            await _uploads.DeleteAsync(id, cancellationToken);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}

public sealed record UpdateUploadStatusRequest(MemoryUploadStatus Status);
public sealed record UploadStatsResponse(int TotalUploads, int GuestCount);
