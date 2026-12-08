using HotChocolate;

namespace Api.Shared.Services.Models;

[GraphQLDescription("Categories of locations supported by the platform.")]
public enum LocationType
{
    [GraphQLDescription("A private location managed for an organization.")]
    Private,

    [GraphQLDescription("A location listed for Marketplace discovery.")]
    Marketplace,
}

public static class LocationTypeConstants
{
    public const string Private = "PRIVATE";
    public const string Marketplace = "MARKETPLACE";
}

public static class LocationTypeExtensions
{
    extension(LocationType? src)
    {
        public string? ToNullableLocationType() =>
            src is null
                ? null
                : src switch
                {
                    LocationType.Private => LocationTypeConstants.Private,
                    LocationType.Marketplace => LocationTypeConstants.Marketplace,
                    _ => throw new ArgumentOutOfRangeException(nameof(src), src,
                        $"Unexpected value for {nameof(src)}: {src}. Update enum mapping or caller input."),
                };
    }

    extension(LocationType src)
    {
        public string ToLocationType() =>
            src switch
            {
                LocationType.Private => LocationTypeConstants.Private,
                LocationType.Marketplace => LocationTypeConstants.Marketplace,
                _ => throw new ArgumentOutOfRangeException(nameof(src), src,
                    $"Unexpected value for {nameof(src)}: {src}. Update enum mapping or caller input."),
            };

        public string ToLocationTypeName() =>
            src switch
            {
                LocationType.Private => "Private",
                LocationType.Marketplace => "Marketplace",
                _ => throw new ArgumentOutOfRangeException(nameof(src), src,
                    $"Unexpected value for {nameof(src)}: {src}. Update enum mapping or caller input."),
            };
    }

    extension(string? src)
    {
        public LocationType? ToNullableLocationType() =>
            src is null
                ? null
                : src switch
                {
                    LocationTypeConstants.Private => LocationType.Private,
                    LocationTypeConstants.Marketplace => LocationType.Marketplace,
                    _ => throw new ArgumentOutOfRangeException(nameof(src), src,
                        $"Unexpected value for {nameof(src)}: {src}. Update enum mapping or caller input."),
                };
    }

    extension(string src)
    {
        public string ToLocationTypeName() =>
            src switch
            {
                LocationTypeConstants.Private => "Private",
                LocationTypeConstants.Marketplace => "Marketplace",
                _ => throw new ArgumentOutOfRangeException(nameof(src), src,
                    $"Unexpected value for {nameof(src)}: {src}. Update enum mapping or caller input."),
            };

        public LocationType ToLocationType() =>
            src switch
            {
                LocationTypeConstants.Private => LocationType.Private,
                LocationTypeConstants.Marketplace => LocationType.Marketplace,
                _ => throw new ArgumentOutOfRangeException(nameof(src), src,
                    $"Unexpected value for {nameof(src)}: {src}. Update enum mapping or caller input."),
            };
    }
}
