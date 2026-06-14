using EventMemory.Domain.Entities;

namespace EventMemory.Application.Abstractions;

public interface IMemoryUploadRepository
{
    Task<MemoryUpload?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MemoryUpload>> ListByEventAsync(Guid eventId, bool includeHidden = false, bool includeDeleted = false, CancellationToken cancellationToken = default);
    Task AddAsync(MemoryUpload upload, CancellationToken cancellationToken = default);
    Task<int> CountGuestsAsync(Guid eventId, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
