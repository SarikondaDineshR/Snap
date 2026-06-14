using EventMemory.Infrastructure.Storage;

namespace EventMemory.Tests;

public sealed class SupabaseObjectPathBuilderTests
{
    [Fact]
    public void Build_Creates_Event_Date_Guid_And_Safe_File_Path()
    {
        var fileId = Guid.Parse("11111111-2222-3333-4444-555555555555");
        var createdAt = new DateTimeOffset(2026, 6, 14, 19, 30, 0, TimeSpan.Zero);

        var path = SupabaseObjectPathBuilder.Build("Ramesh & Geeta Wedding", createdAt, fileId, " My Photo (1).JPG ");

        Assert.Equal("events/ramesh-geeta-wedding/2026/06/11111111222233334444555555555555-my-photo-1-.jpg", path);
    }

    [Fact]
    public void Build_Falls_Back_For_Empty_Event_And_File_Name()
    {
        var fileId = Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee");
        var createdAt = new DateTimeOffset(2026, 1, 2, 0, 0, 0, TimeSpan.Zero);

        var path = SupabaseObjectPathBuilder.Build("", createdAt, fileId, "");

        Assert.Equal("events/event/2026/01/aaaaaaaabbbbccccddddeeeeeeeeeeee-memory.jpg", path);
    }
}
