using NewtonHouse.Core.Dtos.Media;

namespace NewtonHouse.ViewModels
{
    /// <summary>
    /// The four areas of the Multimedia Gallery described in the user manual.
    /// The Media table has no category column, so items are sorted by media type
    /// and by keywords in their description.
    /// </summary>
    public record GallerySection(string Key, string Title, string Caption, string Icon, string Tint);

    public static class GallerySections
    {
        public static readonly GallerySection Photos = new("photos", "Photo & Video Galleries", "School and campus moments", "📸", "nh-tint-1");
        public static readonly GallerySection Trailers = new("trailers", "Production Trailers", "Upcoming plays and productions", "🎭", "nh-tint-2");
        public static readonly GallerySection Sports = new("sports", "Sports Highlights", "Matches, fixtures and results", "🏆", "nh-tint-4");
        public static readonly GallerySection Podcasts = new("podcasts", "Podcast Episodes", "Student and staff interviews", "🎙️", "nh-tint-3");

        public static readonly IReadOnlyList<GallerySection> All = new[] { Photos, Trailers, Sports, Podcasts };

        private static readonly string[] TrailerWords = { "trailer", "production", "play", "musical", "drama", "theatre" };
        private static readonly string[] SportWords = { "sport", "match", " vs", "netball", "rugby", "cricket", "hockey", "soccer", "football", "athletics", "swimming", "cross country", "tennis" };

        public static GallerySection For(MediaDto media)
        {
            var type = media.MediaType ?? string.Empty;
            var text = (media.Description ?? string.Empty).ToLowerInvariant();

            if (type.Equals("Audio", StringComparison.OrdinalIgnoreCase) || text.Contains("podcast")) return Podcasts;
            if (SportWords.Any(w => text.Contains(w))) return Sports;
            if (TrailerWords.Any(w => text.Contains(w))) return Trailers;
            return Photos;
        }

        public static GallerySection? Find(string? key) =>
            All.FirstOrDefault(s => string.Equals(s.Key, key, StringComparison.OrdinalIgnoreCase));
    }
}
