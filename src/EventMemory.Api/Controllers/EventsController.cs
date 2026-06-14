using EventMemory.Application.Events;
using Microsoft.AspNetCore.Mvc;
using QRCoder;

namespace EventMemory.Api.Controllers;

[ApiController]
[Route("api/events")]
public sealed class EventsController : ControllerBase
{
    private readonly EventService _events;
    private readonly IConfiguration _configuration;

    public EventsController(EventService events, IConfiguration configuration)
    {
        _events = events;
        _configuration = configuration;
    }

    [HttpPost]
    public async Task<ActionResult<EventWithLinksResponse>> Create(CreateEventRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var eventResponse = await _events.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetBySlug), new { slug = eventResponse.Slug }, WithLinks(eventResponse));
        }
        catch (ArgumentException ex)
        {
            return ValidationProblem(ex.Message);
        }
    }

    [HttpGet("{slug}")]
    public async Task<ActionResult<EventWithLinksResponse>> GetBySlug(string slug, CancellationToken cancellationToken)
    {
        var eventResponse = await _events.GetBySlugAsync(slug, cancellationToken);
        return eventResponse is null ? NotFound() : Ok(WithLinks(eventResponse));
    }

    [HttpGet("{slug}/qr")]
    public async Task<IActionResult> GetQr(string slug, CancellationToken cancellationToken)
    {
        var eventResponse = await _events.GetBySlugAsync(slug, cancellationToken);
        if (eventResponse is null)
        {
            return NotFound();
        }

        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(GuestUrl(eventResponse.Slug), QRCodeGenerator.ECCLevel.Q);
        var png = new PngByteQRCode(data).GetGraphic(14);
        return File(png, "image/png", $"{eventResponse.Slug}-qr.png");
    }

    private EventWithLinksResponse WithLinks(EventResponse eventResponse) =>
        new(
            eventResponse.Id,
            eventResponse.Name,
            eventResponse.Slug,
            eventResponse.HostName,
            eventResponse.EventDate,
            eventResponse.Location,
            eventResponse.Description,
            eventResponse.CreatedAt,
            GuestUrl(eventResponse.Slug),
            $"{ApiBaseUrl()}/api/events/{eventResponse.Slug}/qr");

    private string GuestUrl(string slug) => $"{FrontendBaseUrl().TrimEnd('/')}/events/{slug}";
    private string FrontendBaseUrl() => _configuration["Frontend:BaseUrl"] ?? "http://localhost:3000";
    private string ApiBaseUrl() => _configuration["Api:BaseUrl"] ?? $"{Request.Scheme}://{Request.Host}";
}

public sealed record EventWithLinksResponse(
    Guid Id,
    string Name,
    string Slug,
    string HostName,
    DateOnly EventDate,
    string Location,
    string? Description,
    DateTimeOffset CreatedAt,
    string GuestUrl,
    string QrCodeUrl);
