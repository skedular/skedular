using Enterprise.Shared.GraphQL.Types;
using HotChocolate;
using HotChocolate.Types.Composite;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("ResourceDetails")]
[EntityKey("id")]
[Shareable]
[GraphQLDescription("Detailed information about resource.")]
public class ResourceDetails : Node
{
    [GraphQLDescription("Display name shown for the resource.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;


    [GraphQLDescription("Inactive for the resource.")]
    [GraphQLName("inactive")]
    public bool Inactive { get; set; }


    [GraphQLDescription("Require booking approval for the resource.")]
    [GraphQLName("requireBookingApproval")]
    public bool RequireBookingApproval { get; set; }


    [GraphQLDescription("Display color assigned to the resource.")]
    [GraphQLName("color")]
    public string? Color { get; set; }


    [GraphQLDescription("Capacity for the resource.")]
    [GraphQLName("capacity")]
    public int Capacity { get; set; }


    [GraphQLDescription("Is available hours overridden for the resource.")]
    [GraphQLName("isAvailableHoursOverridden")]
    public bool IsAvailableHoursOverridden { get; set; }


    [GraphQLDescription("Custom tags for the resource.")]
    [GraphQLName("customTags")]
    public IEnumerable<OrganizationTagDetails> CustomTags { get; set; } = [];


    [GraphQLDescription("Zones for the resource.")]
    [GraphQLName("zones")]
    public IEnumerable<OrganizationTagDetails> Zones { get; set; } = [];


    [GraphQLDescription("Product tags for the resource.")]
    [GraphQLName("productTags")]
    public IEnumerable<OrganizationTagDetails> ProductTags { get; set; } = [];


    [GraphQLDescription("Resource category assigned to the resource.")]
    [GraphQLName("resourceType")]
    public OrganizationTagDetails ResourceType { get; set; } = new();
}
