using EventMemory.Application.Abstractions;
using EventMemory.Application.Common;
using EventMemory.Domain.Entities;

namespace EventMemory.Application.Events;

public sealed class EventService
{
    private readonly IEventRepository _events;

    public EventService(IEventRepository events)
    {
        _events = events;
    }

    public async Task<EventResponse> CreateAsync(CreateEventRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ArgumentException("Event name is required.", nameof(request));
        }

        if (string.IsNullOrWhiteSpace(request.HostName))
        {
            throw new ArgumentException("Host names are required.", nameof(request));
        }

        if (string.IsNullOrWhiteSpace(request.Location))
        {
            throw new ArgumentException("Location is required.", nameof(request));
        }

        var slug = await SlugGenerator.CreateUniqueSlugAsync(
            request.Name,
            candidate => _events.SlugExistsAsync(candidate, cancellationToken));

        var eventEntity = new Event
        {
            Name = request.Name.Trim(),
            Slug = slug,
            HostName = request.HostName.Trim(),
            EventDate = request.EventDate,
            Location = request.Location.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim()
        };

        await _events.AddAsync(eventEntity, cancellationToken);
        await _events.SaveChangesAsync(cancellationToken);

        return EventResponse.FromEntity(eventEntity);
    }

    public async Task<EventResponse?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        var eventEntity = await _events.GetBySlugAsync(slug, cancellationToken);
        return eventEntity is null ? null : EventResponse.FromEntity(eventEntity);
    }
}
