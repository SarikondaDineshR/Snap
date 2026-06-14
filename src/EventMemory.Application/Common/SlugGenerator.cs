using System.Text;
using System.Text.RegularExpressions;

namespace EventMemory.Application.Common;

public static partial class SlugGenerator
{
    public static string CreateBaseSlug(string value)
    {
        var normalized = value.Trim().ToLowerInvariant();
        normalized = NonSlugCharacters().Replace(normalized, "-");
        normalized = RepeatedDashes().Replace(normalized, "-").Trim('-');
        return string.IsNullOrWhiteSpace(normalized) ? "event" : normalized;
    }

    public static async Task<string> CreateUniqueSlugAsync(string value, Func<string, Task<bool>> existsAsync)
    {
        var baseSlug = CreateBaseSlug(value);
        var slug = baseSlug;
        var counter = 2;

        while (await existsAsync(slug))
        {
            slug = $"{baseSlug}-{counter++}";
        }

        return slug;
    }

    [GeneratedRegex("[^a-z0-9]+")]
    private static partial Regex NonSlugCharacters();

    [GeneratedRegex("-+")]
    private static partial Regex RepeatedDashes();
}
