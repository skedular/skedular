using Api.Shared.Services.Models;

namespace Api.Shared.Services.UrlAlignment;

public static class LegacyApiUrlAlignment
{
    public static string? Align(string? value)
    {
        if (string.IsNullOrEmpty(value) || !Uri.TryCreate(value, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            return value;
        }

        var authorityEnd = value.IndexOf('/', value.IndexOf("://", StringComparison.Ordinal) + 3);
        if (authorityEnd < 0)
        {
            return value;
        }

        var path = value.AsSpan(authorityEnd);
        if (path.StartsWith("/v1/core/cdn/", StringComparison.Ordinal) ||
            path.StartsWith("/v1/core/private/", StringComparison.Ordinal))
        {
            return string.Concat(value.AsSpan(0, authorityEnd), "/api/core/v1/", path["/v1/core/".Length..]);
        }

        return value;
    }

    public static IReadOnlyList<string>? AlignLinks(IReadOnlyList<string>? links)
    {
        if (links is null)
        {
            return null;
        }

        var aligned = links.Select(link => Align(link)!).ToList();
        return links.SequenceEqual(aligned) ? links : aligned;
    }

    public static CdnImageFile Align(CdnImageFile image)
    {
        static CdnFile? AlignFile(CdnFile? file)
        {
            if (file is null)
            {
                return null;
            }

            var url = Align(file.Url)!;
            return url == file.Url
                ? file
                : file with
                {
                    Url = url,
                };
        }

        var original = AlignFile(image.Original);
        var thumbnail = AlignFile(image.Thumbnail);
        return original == image.Original && thumbnail == image.Thumbnail
            ? image
            : image with
            {
                Original = original,
                Thumbnail = thumbnail,
            };
    }

    public static ICollection<CdnImageFile>? Align(ICollection<CdnImageFile>? images)
    {
        if (images is null)
        {
            return null;
        }

        var aligned = images.Select(Align).ToList();
        return images.SequenceEqual(aligned) ? images : aligned;
    }
}
