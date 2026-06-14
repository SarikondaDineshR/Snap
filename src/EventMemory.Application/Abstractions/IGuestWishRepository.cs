using EventMemory.Domain.Entities;

namespace EventMemory.Application.Abstractions;

public interface IGuestWishRepository
{
    Task<IReadOnlyList<GuestWish>> ListByEventAsync(Guid eventId, CancellationToken cancellationToken = default);
    Task AddAsync(GuestWish wish, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
