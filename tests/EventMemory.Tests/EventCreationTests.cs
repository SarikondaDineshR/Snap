using EventMemory.Application.Events;
using EventMemory.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EventMemory.Tests;

public sealed class EventCreationTests
{
    [Fact]
    public async Task CreateAsync_Generates_Unique_Slug()
    {
        await using var db = CreateDb();
        var service = new EventService(new EventRepository(db));

        var first = await service.CreateAsync(new CreateEventRequest("Ramesh & Geeta Wedding", "Ramesh & Geeta", new DateOnly(2026, 8, 22), "New Jersey", null));
        var second = await service.CreateAsync(new CreateEventRequest("Ramesh & Geeta Wedding", "Ramesh & Geeta", new DateOnly(2026, 8, 22), "New Jersey", null));

        Assert.Equal("ramesh-geeta-wedding", first.Slug);
        Assert.Equal("ramesh-geeta-wedding-2", second.Slug);
    }

    [Fact]
    public async Task CreateAsync_Rejects_Missing_Name()
    {
        await using var db = CreateDb();
        var service = new EventService(new EventRepository(db));

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateAsync(new CreateEventRequest("", "Host", new DateOnly(2026, 1, 1), "Venue", null)));
    }

    private static EventMemoryDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<EventMemoryDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new EventMemoryDbContext(options);
    }
}
