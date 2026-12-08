using HotChocolate;
using HotChocolate.Types.Composite;

namespace Api.Shared.Services.Models;

[GraphQLName("CdnFile")]
[GraphQLDescription("A file stored in the content delivery network, with its URL and optional dimensions.")]
[Shareable]
public record CdnFile(
    [GraphQLName("url")]
    [property: GraphQLDescription("The public URL where the file can be retrieved.")]
    string Url,
    [GraphQLName("height")]
    [property: GraphQLDescription("The file height in pixels, when known.")]
    int? Height,
    [GraphQLName("width")]
    [property: GraphQLDescription("The file width in pixels, when known.")]
    int? Width);

[GraphQLName("CdnImageFile")]
[GraphQLDescription("An image file with original and thumbnail variants.")]
[Shareable]
public record CdnImageFile(
    [GraphQLName("original")]
    [property: GraphQLDescription("The original image file.")]
    CdnFile? Original,
    [GraphQLName("thumbnail")]
    [property: GraphQLDescription("A smaller thumbnail variant of the image.")]
    CdnFile? Thumbnail);
