using Api.Shared.Services.Models;
using HotChocolate;
using Location.Shared.Models;

namespace Location.Api.Models;

[GraphQLName("LocationPatchField")]
[GraphQLDescription("Location fields that can be updated.")]
public enum LocationPatchField
{
    [GraphQLDescription("Update the location name.")]
    Name,

    [GraphQLDescription("Update the location time zone.")]
    Timezone,

    [GraphQLDescription("Update the owning organization.")]
    Organization,

    [GraphQLDescription("Update location tags.")]
    Tags,

    [GraphQLDescription("Update location profile images.")]
    FeatureImages,

    [GraphQLDescription("Update additional location metadata.")]
    ExtraMetadata,

    [GraphQLDescription("Update customer-facing listing information.")]
    ListingMetadata,

    [GraphQLDescription("Update the physical address.")]
    PhysicalAddress,

    [GraphQLDescription("Update the location ownership claim code.")]
    UniqueClaimCode,
}

[GraphQLName("LocationOpeningHoursPatchField")]
[GraphQLDescription("Opening-hours sections that can be updated.")]
public enum LocationOpeningHoursPatchField
{
    [GraphQLDescription("Update the weekly opening hours.")]
    WeekOpeningHours,
}

[GraphQLName("LocationRestrictedInformationPatchField")]
[GraphQLDescription("Restricted information fields that can be updated.")]
public enum LocationRestrictedInformationPatchField
{
    [GraphQLDescription("Update the heading for this information.")]
    Title,

    [GraphQLDescription("Update the information category.")]
    Category,

    [GraphQLDescription("Update the information content.")]
    Content,

    [GraphQLDescription("Change whether this information is active.")]
    Active,

    [GraphQLDescription("Change the display order.")]
    SortOrder,
}

[GraphQLName("LocationPhysicalAddressPatchField")]
[GraphQLDescription("Physical address fields that can be updated.")]
public enum LocationPhysicalAddressPatchField
{
    [GraphQLDescription("Update the location address.")]
    Address,
}

[GraphQLName("FloorPlanPatchField")]
[GraphQLDescription("Floor plan fields that can be updated.")]
public enum FloorPlanPatchField
{
    [GraphQLDescription("Update the floor plan name.")]
    Name,

    [GraphQLDescription("Update the floor plan image.")]
    Image,

    [GraphQLDescription("Update positions of resources on the floor plan.")]
    ResourcePositions,
}

[GraphQLName("ResourcePositionsPatchField")]
[GraphQLDescription("Resource position collections that can be updated.")]
public enum ResourcePositionsPatchField
{
    [GraphQLDescription("Replace resource positions on the floor plan.")]
    ResourcePositions,
}

[GraphQLName("ResourcePatchField")]
[GraphQLDescription("Resource fields that can be updated.")]
public enum ResourcePatchField
{
    [GraphQLDescription("Update the resource name.")]
    Name,

    [GraphQLDescription("Change whether the resource is inactive.")]
    Inactive,

    [GraphQLDescription("Change whether bookings require approval.")]
    RequireBookingApproval,

    [GraphQLDescription("Update the resource display color.")]
    Color,

    [GraphQLDescription("Update the resource capacity.")]
    Capacity,

    [GraphQLDescription("Update resource tags.")]
    Tags,

    [GraphQLDescription("Update the resource type.")]
    ResourceType,
}

[GraphQLName("LocationResourceAvailableHoursPatchField")]
[GraphQLDescription("Resource availability sections that can be updated.")]
public enum LocationResourceAvailableHoursPatchField
{
    [GraphQLDescription("Update the resource available hours.")]
    AvailableHours,
}

public record LocationPatchRequest(
    Shared.Models.Location Location,
    IReadOnlySet<LocationPatchField> FieldsToUpdate);

public record ResourcePatchRequest(
    Resource Resource,
    IReadOnlySet<ResourcePatchField> FieldsToUpdate);

public record LocationOpeningHoursPatchRequest(
    string Id,
    WeekOpeningHours WeekOpeningHours,
    IReadOnlySet<LocationOpeningHoursPatchField> FieldsToUpdate);

public record LocationRestrictedInformationPatchRequest(
    LocationRestrictedInformation RestrictedInformation,
    IReadOnlySet<LocationRestrictedInformationPatchField> FieldsToUpdate);

public record LocationPhysicalAddressPatchRequest(
    LocationPhysicalAddress PhysicalAddress,
    IReadOnlySet<LocationPhysicalAddressPatchField> FieldsToUpdate);

public record FloorPlanPatchRequest(
    FloorPlan FloorPlan,
    IReadOnlySet<FloorPlanPatchField> FieldsToUpdate);

public record ResourcePositionsPatchRequest(
    string FloorPlanId,
    IReadOnlyList<ResourcePosition> ResourcePositions,
    IReadOnlySet<ResourcePositionsPatchField> FieldsToUpdate);

public record ResourceAvailableHoursPatchRequest(
    string Id,
    bool OverrideAvailableHours,
    WeekOpeningHours? AvailableHours,
    IReadOnlySet<LocationResourceAvailableHoursPatchField> FieldsToUpdate);
