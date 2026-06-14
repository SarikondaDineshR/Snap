using EventMemory.Application.Abstractions;
using EventMemory.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EventMemory.Infrastructure.Data;

public sealed class GuestWishRepository : IGuestWishRepository
{
    private readonly EventMemoryDbContext _db;

    public GuestWishRepository(EventMemoryDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<GuestWish>> ListByEventAsync(Guid eventId, CancellationToken cancellationToken = default) =>
        await _db.GuestWishes.AsNoTracking()
            .Where(w => w.EventId == eventId)
            .OrderByDescending(w => w.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(GuestWish wish, CancellationToken cancellationToken = default) =>
        await _db.GuestWishes.AddAsync(wish, cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _db.SaveChangesAsync(cancellationToken);
}
