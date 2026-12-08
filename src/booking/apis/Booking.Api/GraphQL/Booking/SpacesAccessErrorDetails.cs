using Api.Shared.Services.Offering;
using HotChocolate;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("SpacesAccessErrorDetails")]
[GraphQLDescription("Detailed information about spaces access error.")]
public sealed class SpacesAccessErrorDetails
{
    [GraphQLDescription("Error code for the spaces access error.")]
    [GraphQLName("errorCode")]
    public string ErrorCode { get; set; } = string.Empty;


    [GraphQLDescription("Current lifecycle status of the spaces access error.")]
    [GraphQLName("status")]
    public SpacesSubscriptionStatus Status { get; set; }


    [GraphQLDescription("Coded reason for the spaces access error decision.")]
    [GraphQLName("reasonCode")]
    public SpacesAccessReasonCode ReasonCode { get; set; }


    [GraphQLDescription("Upgrade required for the spaces access error.")]
    [GraphQLName("upgradeRequired")]
    public bool UpgradeRequired { get; set; }


    [GraphQLDescription("Human-readable message describing the spaces access error result.")]
    [GraphQLName("message")]
    public string Message { get; set; } = string.Empty;
}
