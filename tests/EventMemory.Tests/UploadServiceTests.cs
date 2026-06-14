using System.Text;
using EventMemory.Application.Abstractions;
using EventMemory.Application.Events;
using EventMemory.Application.Uploads;
using EventMemory.Infrastructure.Ai;
using EventMemory.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EventMemory.Tests;

public sealed class UploadServiceTests
{
    [Fact]
    public async Task UploadAsync_Saves_File_And_Returns_Approved_Memory()
    {
        await using var db = CreateDb();
        var events = new EventRepository(db);
        var uploads = new MemoryUploadRepository(db);
        var eventService = new EventService(events);
        var uploadService = new UploadService(events, uploads, new FakeStorageService(), new NoOpFaceRecognitionService(), new NoOpAiHighlightService());
        var created = await eventService.CreateAsync(new CreateEventRequest("Fast Upload Wedding", "Host", new DateOnly(2026, 9, 10), "Brooklyn", null));

        await using var stream = new MemoryStream(Encoding.UTF8.GetBytes("fake image"));
        var result = await uploadService.UploadAsync(created.Slug, new UploadMemoryRequest(stream, "photo.jpg", "image/jpeg", null, null));

        Assert.Equal("Approved", result.Status);
        Assert.Equal("image/jpeg", result.FileType);
        Assert.StartsWith("/uploads/fast-upload-wedding/", result.FileUrl);
    }

    [Fact]
    public async Task UploadAsync_Rejects_Unsupported_File_Type()
    {
        await using var db = CreateDb();
        var events = new EventRepository(db);
        var uploads = new MemoryUploadRepository(db);
        var eventService = new EventService(events);
        var uploadService = new UploadService(events, uploads, new FakeStorageService(), new NoOpFaceRecognitionService(), new NoOpAiHighlightService());
        var created = await eventService.CreateAsync(new CreateEventRequest("Test Event", "Host", new DateOnly(2026, 9, 10), "Brooklyn", null));

        await using var stream = new MemoryStream(Encoding.UTF8.GetBytes("bad"));

        await Assert.ThrowsAsync<ArgumentException>(() =>
            uploadService.UploadAsync(created.Slug, new UploadMemoryRequest(stream, "file.exe", "application/octet-stream", null, null)));
    }

    private static EventMemoryDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<EventMemoryDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new EventMemoryDbContext(options);
    }

    private sealed class FakeStorageService : IStorageService
    {
        public Task<StoredFile> SaveAsync(string eventSlug, Stream content, string originalFileName, string contentType, CancellationToken cancellationToken = default) =>
            Task.FromResult(new StoredFile(originalFileName, $"/uploads/{eventSlug}/{originalFileName}", contentType));

        public Task<Stream> OpenReadAsync(string fileUrl, CancellationToken cancellationToken = default) =>
            Task.FromResult<Stream>(new MemoryStream());

        public Task<bool> DeleteAsync(string fileUrl, CancellationToken cancellationToken = default) =>
            Task.FromResult(true);
    }
}
