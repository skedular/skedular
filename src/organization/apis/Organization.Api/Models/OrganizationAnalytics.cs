using HotChocolate;
using Organization.Shared.Models;

namespace Organization.Api.Models;

[GraphQLDescription("Detailed information about organization analytics.")]
public record OrganizationAnalytics(
    string Id,
    IReadOnlyList<OrganizationMemberAttendancePercentage> MemberAttendancePercentage,
    IReadOnlyList<OrganizationDailyBookingsTotal> DailyBookingsTotal);
