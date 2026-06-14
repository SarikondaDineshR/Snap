using EventMemory.Application.Abstractions;
using EventMemory.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EventMemory.Infrastructure.Data;

public sealed class EventRepository : IEventRepository
{
    private readonly EventMemoryDbContext _db;

    public EventRepository(EventMemoryDbContext db)
    {
        _db = db;
    }

    public Task<Event?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default) =>
        _db.Events.AsNoTracking().FirstOrDefaultAsync(e => e.Slug == slug, cancellationToken);

    public Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken = default) =>
        _db.Events.AnyAsync(e => e.Slug == slug, cancellationToken);

    public async Task AddAsync(Event eventEntity, CancellationToken cancellationToken = default) =>
        await _db.Events.AddAsync(eventEntity, cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _db.SaveChangesAsync(cancellationToken);
}
