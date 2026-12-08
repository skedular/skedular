using HotChocolate;
using Location.Api.GraphQL.Location;
using Location.Api.Models;

namespace Location.Api.GraphQL.Resource;

[GraphQLName("UpdateLocationResourceAvailableHoursInput")]
[GraphQLDescription("Input values for update location resource available hours operations.")]
public class UpdateLocationResourceAvailableHoursInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Stable identifier for this record.")]
    [GraphQLName("id")]
    public string Id { get; set; } = string.Empty;


    [GraphQLDescription("Fields to update; omitted fields retain their current values.")]
    [GraphQLName("fieldsToUpdate")]
    public HashSet<LocationResourceAvailableHoursPatchField> FieldsToUpdate { get; set; } = [];


    [GraphQLDescription("Override available hours value to set on the update location resource available hours request.")]
    [GraphQLName("overrideAvailableHours")]
    public bool OverrideAvailableHours { get; set; }


    [GraphQLDescription("Available hours value to set on the update location resource available hours request.")]
    [GraphQLName("availableHours")]
    public WeekOpeningHours? AvailableHours { get; set; }
}
