using Microsoft.AspNetCore.Http;
using System.Text;

namespace NewtonHouse.Core.Security;

public static class FileUploadValidator
{
    public const long DefaultMaxBytes = 5 * 1024 * 1024;

    public static readonly string[] ImageExtensions = [".jpg", ".jpeg", ".png", ".gif", ".webp"];
    public static readonly string[] DocumentExtensions = [".pdf"];
    public static readonly string[] VideoExtensions = [".mp4"];
    public static readonly string[] AudioExtensions = [".mp3"];

    private static readonly Dictionary<string, string[]> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        [".jpg"] = ["image/jpeg", "image/pjpeg"],
        [".jpeg"] = ["image/jpeg", "image/pjpeg"],
        [".png"] = ["image/png"],
        [".gif"] = ["image/gif"],
        [".webp"] = ["image/webp"],
        [".pdf"] = ["application/pdf"],
        [".mp4"] = ["video/mp4"],
        [".mp3"] = ["audio/mpeg", "audio/mp3"]
    };

    private static readonly Dictionary<string, Signature[][]> Signatures = new(StringComparer.OrdinalIgnoreCase)
    {
        [".jpg"] = [[Sig(0, 0xFF, 0xD8, 0xFF)]],
        [".jpeg"] = [[Sig(0, 0xFF, 0xD8, 0xFF)]],
        [".png"] = [[Sig(0, 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A)]],
        [".gif"] = [[Sig(0, "GIF87a")], [Sig(0, "GIF89a")]],
        [".webp"] = [[Sig(0, "RIFF"), Sig(8, "WEBP")]],
        [".pdf"] = [[Sig(0, "%PDF-")]],
        [".mp4"] = [[Sig(4, "ftyp")]],
        [".mp3"] = [[Sig(0, "ID3")], [Sig(0, 0xFF, 0xFB)], [Sig(0, 0xFF, 0xF3)], [Sig(0, 0xFF, 0xF2)]]
    };

    public static IReadOnlyList<string> Validate(IFormFile? file, IEnumerable<string> allowedExtensions, long maxBytes = DefaultMaxBytes)
    {
        List<string> errors = [];

        if (file is null || file.Length == 0)
        {
            errors.Add("Please choose a file to upload.");
            return errors;
        }

        if (file.Length > maxBytes)
        {
            errors.Add($"The file is too large. The maximum size is {FormatSize(maxBytes)}.");
        }

        var fileName = Path.GetFileName(file.FileName ?? string.Empty);
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        var allowed = allowedExtensions.Select(e => e.ToLowerInvariant()).ToArray();

        if (string.IsNullOrEmpty(extension) || !allowed.Contains(extension) || !Signatures.ContainsKey(extension))
        {
            errors.Add($"Only these file types are allowed: {string.Join(", ", allowed)}.");
            return errors;
        }

        if (fileName.Count(c => c == '.') > 1 || fileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
        {
            errors.Add("The file name contains characters that are not allowed.");
        }

        if (AllowedContentTypes.TryGetValue(extension, out var contentTypes)
            && !contentTypes.Contains(file.ContentType ?? string.Empty, StringComparer.OrdinalIgnoreCase))
        {
            errors.Add("The file type does not match its extension.");
        }

        if (!HasValidSignature(file, extension))
        {
            errors.Add("The file content does not match its type. It may be corrupted or unsafe.");
        }

        return errors;
    }

    public static string CreateSafeFileName(string originalFileName)
    {
        var extension = Path.GetExtension(originalFileName ?? string.Empty).ToLowerInvariant();
        return $"{Guid.NewGuid():N}{extension}";
    }

    public static string FormatSize(long bytes)
    {
        if (bytes >= 1024 * 1024)
        {
            return $"{bytes / 1024d / 1024d:0.#} MB";
        }

        return $"{bytes / 1024d:0.#} KB";
    }

    private static bool HasValidSignature(IFormFile file, string extension)
    {
        if (!Signatures.TryGetValue(extension, out var alternatives))
        {
            return false;
        }

        var headerLength = alternatives.SelectMany(a => a).Max(s => s.Offset + s.Bytes.Length);
        var header = new byte[headerLength];
        int read;

        using (var stream = file.OpenReadStream())
        {
            read = stream.ReadAtLeast(header, headerLength, throwOnEndOfStream: false);
        }

        return alternatives.Any(set => set.All(sig =>
            sig.Offset + sig.Bytes.Length <= read
            && header.AsSpan(sig.Offset, sig.Bytes.Length).SequenceEqual(sig.Bytes)));
    }

    private static Signature Sig(int offset, params byte[] bytes) => new(offset, bytes);

    private static Signature Sig(int offset, string ascii) => new(offset, Encoding.ASCII.GetBytes(ascii));

    private sealed record Signature(int Offset, byte[] Bytes);
}