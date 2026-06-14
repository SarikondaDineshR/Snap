using EventMemory.Application.Abstractions;
using EventMemory.Domain.Entities;

namespace EventMemory.Application.Wishes;

public sealed class WishService
{
    private readonly IEventRepository _events;
    private readonly IGuestWishRepository _wishes;

    public WishService(IEventRepository events, IGuestWishRepository wishes)
    {
        _events = events;
        _wishes = wishes;
    }

    public async Task<GuestWishResponse> CreateAsync(string slug, CreateWishRequest request, CancellationToken cancellationToken = default)
    {
        var eventEntity = await _events.GetBySlugAsync(slug, cancellationToken)
            ?? throw new KeyNotFoundException("Event not found.");

        if (string.IsNullOrWhiteSpace(request.Message))
        {
            throw new ArgumentException("Wish message is required.", nameof(request));
        }

        var wish = new GuestWish
        {
            EventId = eventEntity.Id,
            GuestName = string.IsNullOrWhiteSpace(request.GuestName) ? null : request.GuestName.Trim(),
            Message = request.Message.Trim()
        };

        await _wishes.AddAsync(wish, cancellationToken);
        await _wishes.SaveChangesAsync(cancellationToken);

        return GuestWishResponse.FromEntity(wish);
    }

    public async Task<IReadOnlyList<GuestWishResponse>> ListAsync(string slug, CancellationToken cancellationToken = default)
    {
        var eventEntity = await _events.GetBySlugAsync(slug, cancellationToken)
            ?? throw new KeyNotFoundException("Event not found.");

        var wishes = await _wishes.ListByEventAsync(eventEntity.Id, cancellationToken);
        return wishes.Select(GuestWishResponse.FromEntity).ToList();
    }
}
