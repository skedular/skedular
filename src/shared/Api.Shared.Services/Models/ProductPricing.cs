using System.Text.Json;
using System.Text.Json.Serialization;
using HotChocolate;
using HotChocolate.Types.Composite;

namespace Api.Shared.Services.Models;

[GraphQLDescription("Price, fulfilment, duration, cancellation, and payment settings for a product pricing option.")]
[Shareable]
public record ProductPricing(
    [property: GraphQLDescription("Identifier of this pricing option.")]
    string Id,
    [property: GraphQLDescription("Position of this pricing option in the product ordering.")]
    int Index,
    [property: GraphQLDescription("Customer-facing text for this pricing option.")]
    ListingMetadata ListingMetadata,
    [property: GraphQLDescription("Recurring membership term, when applicable.")]
    [property: JsonConverter(typeof(JsonStringEnumConverter))]
    MembershipTerm MembershipTerm,
    [property: GraphQLDescription("Price charged for this pricing option.")]
    decimal Price,
    [property: GraphQLDescription("Whether the price includes applicable taxes.")]
    bool IsTaxInclusive,
    [property: GraphQLDescription("Whether this pricing option can renew automatically as a subscription.")]
    bool SupportsSubscriptionAutoRenewal,
    [property: GraphQLDescription("Payment methods accepted for this pricing option.")]
    IReadOnlyList<PaymentMethod> AcceptedPaymentMethods,
    [property: GraphQLDescription("Whether payment is collected upfront or in arrears.")]
    [property: JsonConverter(typeof(JsonStringEnumConverter))]
    ProductPricingBillingMode BillingMode,
    [property: GraphQLDescription("Minimum bookable duration in minutes, when constrained.")]
    int? MinDurationMinutes,
    [property: GraphQLDescription("Maximum bookable duration in minutes, when constrained.")]
    int? MaxDurationMinutes,
    [property: GraphQLDescription("Maximum time in minutes resources may remain held while card payment is completed.")]
    int MaxAllowedResourcesLockTimePaidViaCard,
    [property: GraphQLDescription("Maximum time in minutes resources may remain held while bank transfer payment is completed.")]
    int MaxAllowedResourcesLockTimePaidViaBankTransfer,
    [property: GraphQLDescription("Number of matching resources required for a booking.")]
    int NumberOfResourcesToBook,
    [property: GraphQLDescription("Cancellation and refund policy applied to this pricing option.")]
    [property: JsonConverter(typeof(JsonStringEnumConverter))]
    ProductPricingCancellationPolicyType CancellationPolicyType,
    [property: GraphQLDescription("Refund percentages available at the configured cancellation cutoffs.")]
    IReadOnlyList<ProductPricingCancellationRefundRule> CancellationRefundRules,
    [property: GraphQLDescription("Days of the week on which this pricing option can be booked.")]
    [property: JsonConverter(typeof(DayOfWeekListJsonConverter))]
    IReadOnlyList<DayOfWeek>? AvailableDays = null,
    [property: GraphQLDescription("Number of days per week required for this pricing option.")]
    int? RequiredDaysPerWeek = null,
    [property: GraphQLDescription("Whether the purchase is fulfilled as a reservation or entitlement.")]
    [property: JsonConverter(typeof(JsonStringEnumConverter))]
    ProductPricingFulfillmentType FulfillmentType = ProductPricingFulfillmentType.Reservation,
    [property: GraphQLDescription("Number of credits granted when fulfilled as an entitlement.")]
    int? EntitlementCreditQuantity = null,
    [property: GraphQLDescription("Number of days an entitlement remains valid.")]
    int? EntitlementValidityDays = null,
    [property: GraphQLDescription("Unit used to display the minimum duration.")]
    [property: JsonConverter(typeof(JsonStringEnumConverter))]
    DurationDisplayUnit? MinDurationDisplayUnit = null,
    [property: GraphQLDescription("Unit used to display the maximum duration.")]
    [property: JsonConverter(typeof(JsonStringEnumConverter))]
    DurationDisplayUnit? MaxDurationDisplayUnit = null,
    [property: GraphQLDescription("Unit used to display the card payment resource hold limit.")]
    [property: JsonConverter(typeof(JsonStringEnumConverter))]
    DurationDisplayUnit? MaxAllowedResourcesLockTimePaidViaCardDisplayUnit = null,
    [property: GraphQLDescription("Unit used to display the bank transfer resource hold limit.")]
    [property: JsonConverter(typeof(JsonStringEnumConverter))]
    DurationDisplayUnit? MaxAllowedResourcesLockTimePaidViaBankTransferDisplayUnit = null)
{
    public static ProductPricing Empty(string id) =>
        new(
            id,
            int.MinValue,
            ListingMetadata.Empty,
            MembershipTerm.NotSet,
            int.MinValue,
            false,
            false,
            [],
            ProductPricingBillingMode.NotSet,
            null,
            null,
            int.MinValue,
            int.MinValue,
            int.MinValue,
            ProductPricingCancellationPolicyType.NotSet,
            []);
}

/// <summary>Persists price availability as readable JSON strings while retaining enum models.</summary>
public sealed class DayOfWeekListJsonConverter : JsonConverter<IReadOnlyList<DayOfWeek>>
{
    public override IReadOnlyList<DayOfWeek> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var days = JsonSerializer.Deserialize<List<string>>(ref reader, options) ?? [];
        return [.. days.Select(Enum.Parse<DayOfWeek>)];
    }

    public override void Write(Utf8JsonWriter writer, IReadOnlyList<DayOfWeek> value, JsonSerializerOptions options) =>
        JsonSerializer.Serialize(writer, value.Select(item => item.ToString()).ToList(), options);
}
