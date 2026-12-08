using Api.Shared.Services.Models;
using HotChocolate;
using Location.Shared.Models;

// ReSharper disable ClassNeverInstantiated.Global

namespace Location.Api.GraphQL.Location;

[GraphQLName("AddLocationInput")]
[GraphQLDescription("Input values for add location operations.")]
public class AddLocationInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Stable identifier for this record.")]
    [GraphQLName("id")]
    public string? Id { get; set; }


    [GraphQLDescription("Display name to assign to the record.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;


    [GraphQLDescription("Identifier of the organization to which the request applies.")]
    [GraphQLName("organizationId")]
    public string? OrganizationId { get; set; }


    [GraphQLDescription("Organization custom domain used to scope the request.")]
    [GraphQLName("organizationCustomDomain")]
    public string? OrganizationCustomDomain { get; set; }


    [GraphQLDescription("Timezone value to set on the add location request.")]
    [GraphQLName("timezone")]
    public string? Timezone { get; set; }


    [GraphQLDescription("Type value to set on the add location request.")]
    [GraphQLName("type")]
    public LocationType Type { get; set; }


    [GraphQLDescription("Tag ids value to set on the add location request.")]
    [GraphQLName("tagIds")]
    public IEnumerable<string> TagIds { get; set; } = [];


    [GraphQLDescription("Images to show on the public listing.")]
    [GraphQLName("featureImages")]
    public IEnumerable<CdnImageFile>? FeatureImages { get; set; } = [];


    [GraphQLDescription("Physical address value to set on the add location request.")]
    [GraphQLName("physicalAddress")]
    public LocationPhysicalAddressInput? PhysicalAddress { get; set; }


    [GraphQLDescription("Extra metadata value to set on the add location request.")]
    [GraphQLName("extraMetadata")]
    public LocationExtraMetadata? ExtraMetadata { get; set; }


    [GraphQLDescription("Week opening hours value to set on the add location request.")]
    [GraphQLName("weekOpeningHours")]
    public WeekOpeningHours? WeekOpeningHours { get; set; }


    [GraphQLDescription("Listing metadata value to set on the add location request.")]
    [GraphQLName("listingMetadata")]
    public ListingMetadata? ListingMetadata { get; set; } = ListingMetadata.Empty;
}
