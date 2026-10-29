namespace NewtonHouse.Core.Dtos.Media;

/// <summary>
/// One of the four areas of the Multimedia Gallery described in the user manual.
/// </summary>
public record GallerySectionDto(string Key, string Title, string Caption, string Icon, string Tint);

/// <summary>
/// Sorts gallery media into sections. The Media table has no category column,
/// so items are sorted by media type and by keywords in their description.
/// </summary>
public static class GallerySections
{
    public static readonly GallerySectionDto Photos = new("photos", "Photo & Video Galleries", "School and campus moments", "📸", "nh-tint-1");
    public static readonly GallerySectionDto Trailers = new("trailers", "Production Trailers", "Upcoming plays and productions", "🎭", "nh-tint-2");
    public static readonly GallerySectionDto Sports = new("sports", "Sports Highlights", "Matches, fixtures and results", "🏆", "nh-tint-4");
    public static readonly GallerySectionDto Podcasts = new("podcasts", "Podcast Episodes", "Student and staff interviews", "🎙️", "nh-tint-3");

    public static readonly IReadOnlyList<GallerySectionDto> All = new[] { Photos, Trailers, Sports, Podcasts };

    private static readonly string[] TrailerWords = { "trailer", "production", "play", "musical", "drama", "theatre" };
    private static readonly string[] SportWords = { "sport", "match", " vs", "netball", "rugby", "cricket", "hockey", "soccer", "football", "athletics", "swimming", "cross country", "tennis" };

    public static GallerySectionDto For(MediaDto media)
    {
        var type = media.MediaType ?? string.Empty;
        var text = (media.Description ?? string.Empty).ToLowerInvariant();

        if (type.Equals("Audio", StringComparison.OrdinalIgnoreCase) || text.Contains("podcast")) return Podcasts;
        if (SportWords.Any(w => text.Contains(w))) return Sports;
        if (TrailerWords.Any(w => text.Contains(w))) return Trailers;
        return Photos;
    }

    public static GallerySectionDto? Find(string? key) =>
        All.FirstOrDefault(s => string.Equals(s.Key, key, StringComparison.OrdinalIgnoreCase));
}
