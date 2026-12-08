using HotChocolate;
using Location.Api.Models;

namespace Location.Api.GraphQL.Location;

[GraphQLName("UpdateLocationOpeningHoursInput")]
[GraphQLDescription("Input values for update location opening hours operations.")]
public class UpdateLocationOpeningHoursInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Stable identifier for this record.")]
    [GraphQLName("id")]
    public string Id { get; set; } = string.Empty;


    [GraphQLDescription("Fields to update; omitted fields retain their current values.")]
    [GraphQLName("fieldsToUpdate")]
    public HashSet<LocationOpeningHoursPatchField> FieldsToUpdate { get; set; } = [];


    [GraphQLDescription("Week opening hours value to set on the update location opening hours request.")]
    [GraphQLName("weekOpeningHours")]
    public WeekOpeningHours WeekOpeningHours { get; set; } = new();
}
