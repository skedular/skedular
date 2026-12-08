using HotChocolate;

namespace Api.Shared.Services.Models;

[GraphQLDescription("Lifecycle states for an invitation to join a team.")]
public enum InvitationStatus
{
    [GraphQLDescription("The invitation has been sent and awaits the invitee response.")]
    Pending,

    [GraphQLDescription("The invitee accepted the invitation.")]
    Accepted,

    [GraphQLDescription("The invitee rejected the invitation.")]
    Rejected,

    [GraphQLDescription("The invitation was cancelled before acceptance.")]
    Cancelled,

    [GraphQLDescription("The invitation expired before acceptance.")]
    Expired,
}

public static class InvitationStatusConstants
{
    public const string Pending = "PENDING";
    public const string Accepted = "ACCEPTED";
    public const string Rejected = "REJECTED";
    public const string Cancelled = "CANCELLED";
    public const string Expired = "EXPIRED";
}

public static class InvitationStatusExtensions
{
    extension(string src)
    {
        public InvitationStatus ToInvitationStatus() =>
            src switch
            {
                InvitationStatusConstants.Pending => InvitationStatus.Pending,
                InvitationStatusConstants.Accepted => InvitationStatus.Accepted,
                InvitationStatusConstants.Rejected => InvitationStatus.Rejected,
                InvitationStatusConstants.Cancelled => InvitationStatus.Cancelled,
                InvitationStatusConstants.Expired => InvitationStatus.Expired,
                _ => throw new ArgumentOutOfRangeException(nameof(src), src,
                    $"Unexpected value for {nameof(src)}: {src}. Update enum mapping or caller input."),
            };
    }

    extension(InvitationStatus src)
    {
        public string ToInvitationStatus() =>
            src switch
            {
                InvitationStatus.Pending => InvitationStatusConstants.Pending,
                InvitationStatus.Accepted => InvitationStatusConstants.Accepted,
                InvitationStatus.Rejected => InvitationStatusConstants.Rejected,
                InvitationStatus.Cancelled => InvitationStatusConstants.Cancelled,
                InvitationStatus.Expired => InvitationStatusConstants.Expired,
                _ => throw new ArgumentOutOfRangeException(nameof(src), src,
                    $"Unexpected value for {nameof(src)}: {src}. Update enum mapping or caller input."),
            };

        public string ToInvitationStatusName() =>
            src switch
            {
                InvitationStatus.Pending => "Pending",
                InvitationStatus.Accepted => "Accepted",
                InvitationStatus.Rejected => "Rejected",
                InvitationStatus.Cancelled => "Cancelled",
                InvitationStatus.Expired => "Expired",
                _ => throw new ArgumentOutOfRangeException(nameof(src), src,
                    $"Unexpected value for {nameof(src)}: {src}. Update enum mapping or caller input."),
            };
    }
}
