using System.Text.RegularExpressions;

namespace EventMemory.Infrastructure.Storage;

public static partial class SupabaseObjectPathBuilder
{
    public static string Build(string eventSlug, DateTimeOffset createdAt, Guid fileId, string originalFileName)
    {
        var safeEventSlug = SanitizeSegment(eventSlug, fallback: "event");
        var safeFileName = SanitizeFileName(originalFileName);

        return string.Join('/',
            "events",
            safeEventSlug,
            createdAt.UtcDateTime.ToString("yyyy"),
            createdAt.UtcDateTime.ToString("MM"),
            $"{fileId:N}-{safeFileName}");
    }

    public static string SanitizeFileName(string fileName)
    {
        var name = Path.GetFileName(fileName);
        if (string.IsNullOrWhiteSpace(name))
        {
            return "memory.jpg";
        }

        name = name.Trim().Replace(' ', '-');
        name = UnsafeFileNameCharacters().Replace(name, "-");
        name = RepeatedDashes().Replace(name, "-").Trim('-', '.');

        return string.IsNullOrWhiteSpace(name) ? "memory.jpg" : name.ToLowerInvariant();
    }

    private static string SanitizeSegment(string value, string fallback)
    {
        var segment = value.Trim().ToLowerInvariant();
        segment = UnsafePathSegmentCharacters().Replace(segment, "-");
        segment = RepeatedDashes().Replace(segment, "-").Trim('-');
        return string.IsNullOrWhiteSpace(segment) ? fallback : segment;
    }

    [GeneratedRegex("[^a-zA-Z0-9._-]+")]
    private static partial Regex UnsafeFileNameCharacters();

    [GeneratedRegex("[^a-z0-9_-]+")]
    private static partial Regex UnsafePathSegmentCharacters();

    [GeneratedRegex("-+")]
    private static partial Regex RepeatedDashes();
}
