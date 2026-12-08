using Booking.Api.Services.Authorization;
using HotChocolate;
using HotChocolate.Types;

namespace Booking.Api.GraphQL.Permissions;

[QueryType]
[GraphQLDescription("Queries for bookings, refunds, entitlements, subscriptions, payments, and resource availability.")]
public class RootQuery
{
    [UseResolverScope]
    [GraphQLDescription("Returns organization booking permissions matching the supplied criteria.")]
    public async Task<OrganizationBookingPermissions> OrganizationBookingPermissionsAsync(
        [GraphQLDescription("Identifier of the organization used to scope the request.")]
        string? organizationId,
        [GraphQLDescription("Custom domain of the organization used to scope the request.")]
        string? organizationCustomDomain,
        [Service]
        IOrganizationAuthorizationService organizationAuthorizationService,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(organizationId) && string.IsNullOrWhiteSpace(organizationCustomDomain))
        {
            return new OrganizationBookingPermissions
            {
                CanAddBooking = false,
                CanUpdateBooking = false,
                CanDeleteBooking = false,
            };
        }

        var permissions = await organizationAuthorizationService.GetPermissionsAsync(
            organizationId,
            organizationCustomDomain,
            cancellationToken);

        return new OrganizationBookingPermissions
        {
            CanViewBookings = permissions.CanViewBookings,
            CanAddBooking = permissions.CanAddBooking,
            CanUpdateBooking = permissions.CanUpdateBooking,
            CanDeleteBooking = permissions.CanDeleteBooking,
            CanModifyPaymentMethod = permissions.CanModifyPaymentMethod,
        };
    }

    [UseResolverScope]
    [GraphQLDescription("Returns team booking permissions matching the supplied criteria.")]
    public async Task<TeamBookingPermissions> TeamBookingPermissionsAsync(
        [GraphQLDescription("Identifier of the team used to scope the request.")]
        string teamId,
        [Service]
        ITeamAuthorizationService teamAuthorizationService,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(teamId))
        {
            return new TeamBookingPermissions
            {
                CanAddBooking = false,
                CanUpdateBooking = false,
                CanDeleteBooking = false,
            };
        }

        var permissions = await teamAuthorizationService.GetPermissionsAsync(teamId, cancellationToken);
        return new TeamBookingPermissions
        {
            CanAddBooking = permissions.CanAddBooking,
            CanUpdateBooking = permissions.CanUpdateBooking,
            CanDeleteBooking = permissions.CanDeleteBooking,
        };
    }
}
