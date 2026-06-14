using EventMemory.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EventMemory.Infrastructure.Data;

public static class DemoSeeder
{
    public static async Task SeedAsync(EventMemoryDbContext db, CancellationToken cancellationToken = default)
    {
        if (await db.Events.AnyAsync(e => e.Slug == "ramesh-geeta-wedding", cancellationToken))
        {
            return;
        }

        var demoEvent = new Event
        {
            Name = "Ramesh & Geeta Wedding",
            Slug = "ramesh-geeta-wedding",
            HostName = "Ramesh & Geeta",
            EventDate = new DateOnly(2026, 8, 22),
            Location = "New Jersey",
            Description = "A demo wedding album for EventMemory AI."
        };

        demoEvent.Wishes.Add(new GuestWish { GuestName = "Anita", Message = "Wishing you a lifetime of laughter and beautiful memories." });
        demoEvent.Wishes.Add(new GuestWish { GuestName = "Vikram", Message = "Congratulations. This celebration was unforgettable." });
        demoEvent.Uploads.Add(new MemoryUpload
        {
            FileName = "sample-memory-1.svg",
            FileUrl = "/uploads/ramesh-geeta-wedding/sample-memory-1.svg",
            FileType = "image/svg+xml",
            UploadedByName = "Demo Guest",
            Status = MemoryUploadStatus.Approved
        });
        demoEvent.Uploads.Add(new MemoryUpload
        {
            FileName = "sample-memory-2.svg",
            FileUrl = "/uploads/ramesh-geeta-wedding/sample-memory-2.svg",
            FileType = "image/svg+xml",
            UploadedByName = "Demo Guest",
            Status = MemoryUploadStatus.Approved
        });

        await db.Events.AddAsync(demoEvent, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
    }
}
