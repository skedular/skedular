using HotChocolate;

namespace Booking.Api.GraphQL.Permissions;

[GraphQLName("OrganizationBookingPermissions")]
[GraphQLDescription("Detailed information about organization booking permissions.")]
public class OrganizationBookingPermissions
{
    [GraphQLDescription("Can view bookings for the organization booking permissions.")]
    [GraphQLName("canViewBookings")]
    public bool CanViewBookings { get; set; }


    [GraphQLDescription("Can add booking for the organization booking permissions.")]
    [GraphQLName("canAddBooking")]
    public bool CanAddBooking { get; set; }


    [GraphQLDescription("Can update booking for the organization booking permissions.")]
    [GraphQLName("canUpdateBooking")]
    public bool CanUpdateBooking { get; set; }


    [GraphQLDescription("Can delete booking for the organization booking permissions.")]
    [GraphQLName("canDeleteBooking")]
    public bool CanDeleteBooking { get; set; }


    [GraphQLDescription("Can modify payment method for the organization booking permissions.")]
    [GraphQLName("canModifyPaymentMethod")]
    public bool CanModifyPaymentMethod { get; set; }
}
