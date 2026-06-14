using EventMemory.Application.Abstractions;
using EventMemory.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EventMemory.Infrastructure.Data;

public sealed class MemoryUploadRepository : IMemoryUploadRepository
{
    private readonly EventMemoryDbContext _db;

    public MemoryUploadRepository(EventMemoryDbContext db)
    {
        _db = db;
    }

    public Task<MemoryUpload?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _db.MemoryUploads.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    public async Task<IReadOnlyList<MemoryUpload>> ListByEventAsync(Guid eventId, bool includeHidden = false, bool includeDeleted = false, CancellationToken cancellationToken = default)
    {
        var query = _db.MemoryUploads.AsNoTracking().Where(u => u.EventId == eventId);

        if (!includeDeleted)
        {
            query = query.Where(u => u.Status != MemoryUploadStatus.Deleted);
        }

        if (!includeHidden)
        {
            query = query.Where(u => u.Status == MemoryUploadStatus.Approved);
        }

        return await query.OrderByDescending(u => u.CreatedAt).ToListAsync(cancellationToken);
    }

    public async Task AddAsync(MemoryUpload upload, CancellationToken cancellationToken = default) =>
        await _db.MemoryUploads.AddAsync(upload, cancellationToken);

    public Task<int> CountGuestsAsync(Guid eventId, CancellationToken cancellationToken = default) =>
        _db.MemoryUploads
            .Where(u => u.EventId == eventId && u.Status != MemoryUploadStatus.Deleted)
            .Select(u => u.UploadedByEmailOrPhone ?? u.UploadedByName ?? u.Id.ToString())
            .Distinct()
            .CountAsync(cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _db.SaveChangesAsync(cancellationToken);
}
