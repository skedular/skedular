using Api.Shared.Services.Models;
using HotChocolate;
using Location.Api.Models;
using Location.Shared.Models;

namespace Location.Api.GraphQL.Location;

[GraphQLName("UpdateLocationInput")]
[GraphQLDescription("Input values for update location operations.")]
public class UpdateLocationInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Stable identifier for this record.")]
    [GraphQLName("id")]
    public string Id { get; set; } = string.Empty;


    [GraphQLDescription("Fields to update; omitted fields retain their current values.")]
    [GraphQLName("fieldsToUpdate")]
    public HashSet<LocationPatchField> FieldsToUpdate { get; set; } = [];


    [GraphQLDescription("Display name to assign to the record.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;


    [GraphQLDescription("Timezone value to set on the update location request.")]
    [GraphQLName("timezone")]
    public string? Timezone { get; set; }


    [GraphQLDescription("Type value to set on the update location request.")]
    [GraphQLName("type")]
    public LocationType Type { get; set; }


    [GraphQLDescription("Tag ids value to set on the update location request.")]
    [GraphQLName("tagIds")]
    public IEnumerable<string> TagIds { get; set; } = [];


    [GraphQLDescription("Images to show on the public listing.")]
    [GraphQLName("featureImages")]
    public IEnumerable<CdnImageFile>? FeatureImages { get; set; } = [];


    [GraphQLDescription("Extra metadata value to set on the update location request.")]
    [GraphQLName("extraMetadata")]
    public LocationExtraMetadata? ExtraMetadata { get; set; }


    [GraphQLDescription("Listing metadata value to set on the update location request.")]
    [GraphQLName("listingMetadata")]
    public ListingMetadata? ListingMetadata { get; set; } = ListingMetadata.Empty;
}
