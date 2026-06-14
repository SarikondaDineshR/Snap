using EventMemory.Domain.Entities;

namespace EventMemory.Application.Events;

public sealed record CreateEventRequest(
    string Name,
    string HostName,
    DateOnly EventDate,
    string Location,
    string? Description);

public sealed record EventResponse(
    Guid Id,
    string Name,
    string Slug,
    string HostName,
    DateOnly EventDate,
    string Location,
    string? Description,
    DateTimeOffset CreatedAt)
{
    public static EventResponse FromEntity(Event eventEntity) =>
        new(eventEntity.Id, eventEntity.Name, eventEntity.Slug, eventEntity.HostName, eventEntity.EventDate, eventEntity.Location, eventEntity.Description, eventEntity.CreatedAt);
}
