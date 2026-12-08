using HotChocolate;

namespace Booking.Api.GraphQL.Permissions;

[GraphQLName("TeamBookingPermissions")]
[GraphQLDescription("Detailed information about team booking permissions.")]
public class TeamBookingPermissions
{
    [GraphQLDescription("Can add booking for the team booking permissions.")]
    [GraphQLName("canAddBooking")]
    public bool CanAddBooking { get; set; }


    [GraphQLDescription("Can update booking for the team booking permissions.")]
    [GraphQLName("canUpdateBooking")]
    public bool CanUpdateBooking { get; set; }


    [GraphQLDescription("Can delete booking for the team booking permissions.")]
    [GraphQLName("canDeleteBooking")]
    public bool CanDeleteBooking { get; set; }
}
