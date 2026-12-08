using Booking.Shared.Models;
using HotChocolate;

namespace Booking.Api.GraphQL.ResourceAvailability;

[GraphQLName("ResourceDayViewDetails")]
[GraphQLDescription("Detailed information about resource day view.")]
public class ResourceDayViewDetails
{
    [GraphQLDescription("Identifiers for the related resource record.")]
    [GraphQLName("resourceId")]
    public string ResourceId { get; set; } = string.Empty;


    [GraphQLDescription("Resource name for the resource day view.")]
    [GraphQLName("resourceName")]
    public string ResourceName { get; set; } = string.Empty;


    [GraphQLDescription("Resource category assigned to the resource day view.")]
    [GraphQLName("resourceType")]
    public string ResourceType { get; set; } = string.Empty;


    [GraphQLDescription("Identifiers for the related location record.")]
    [GraphQLName("locationId")]
    public string LocationId { get; set; } = string.Empty;


    [GraphQLDescription("Location name for the resource day view.")]
    [GraphQLName("locationName")]
    public string LocationName { get; set; } = string.Empty;


    [GraphQLDescription("Identifiers for the related floor record.")]
    [GraphQLName("floorId")]
    public string? FloorId { get; set; }


    [GraphQLDescription("Floor name for the resource day view.")]
    [GraphQLName("floorName")]
    public string? FloorName { get; set; }


    [GraphQLDescription("Identifiers for the related zone record.")]
    [GraphQLName("zoneId")]
    public string? ZoneId { get; set; }


    [GraphQLDescription("Zone name for the resource day view.")]
    [GraphQLName("zoneName")]
    public string? ZoneName { get; set; }


    [GraphQLDescription("Time boundary for date.")]
    [GraphQLName("date")]
    public DateOnly Date { get; set; }


    [GraphQLDescription("Current lifecycle status of the resource day view.")]
    [GraphQLName("status")]
    public ResourceAvailabilityClassification Status { get; set; }


    [GraphQLDescription("Opening from for the resource day view.")]
    [GraphQLName("openingFrom")]
    public TimeOnly? OpeningFrom { get; set; }


    [GraphQLDescription("Opening until for the resource day view.")]
    [GraphQLName("openingUntil")]
    public TimeOnly? OpeningUntil { get; set; }


    [GraphQLDescription("Total opening minutes for the resource day view.")]
    [GraphQLName("totalOpeningMinutes")]
    public int TotalOpeningMinutes { get; set; }


    [GraphQLDescription("Booked minutes for the resource day view.")]
    [GraphQLName("bookedMinutes")]
    public int BookedMinutes { get; set; }


    [GraphQLDescription("Booking windows for the resource day view.")]
    [GraphQLName("bookingWindows")]
    public IEnumerable<BookingWindowDetails> BookingWindows { get; set; } = [];
}
