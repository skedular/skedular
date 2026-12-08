using System.Text.Json.Serialization;
using HotChocolate;
using HotChocolate.Types.Composite;

namespace Api.Shared.Services.Models;

[GraphQLDescription("A cancellation cutoff and the refund percentage available at that cutoff.")]
[Shareable]
public record ProductPricingCancellationRefundRule(
    [property: GraphQLDescription("Number of minutes before the booking start time for this cancellation cutoff.")]
    int MinutesBefore,
    [property: GraphQLDescription("Percentage of the price refunded when cancelled before this cutoff.")]
    int RefundPercentage,
    [property: GraphQLDescription("Display unit for the cancellation cutoff; MinutesBefore remains measured in minutes and this unit affects presentation only.")]
    [property: JsonConverter(typeof(JsonStringEnumConverter))]
    DurationDisplayUnit? DisplayUnit = null)
{
    public static ProductPricingCancellationRefundRule Empty => new(int.MinValue, int.MinValue);
}
