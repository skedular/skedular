using HotChocolate;

namespace Customer.Shared.Models;

[GraphQLDescription("The product channel from which customer feedback was submitted.")]
public enum FeedbackChannelType
{
    [GraphQLDescription("Feedback submitted through the Skedular web application.")]
    Web = 0,

    [GraphQLDescription("Feedback submitted through Slack.")]
    Slack = 1,

    [GraphQLDescription("Feedback submitted through Microsoft Teams.")]
    MsTeams = 2,
}

public static class FeedbackChannelTypeConstants
{
    public const string Web = "WEB";
    public const string Slack = "SLACK";
    public const string MsTeams = "MSTEAMS";
}
