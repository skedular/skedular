using Api.Shared.Services.Models;
using Enterprise.Shared.Version;
using HotChocolate;
using HotChocolate.Types;
using Marketplace.Api.GraphQL.Product;
using Constants = Api.Shared.Services.Constants;
using Version = Enterprise.Shared.GraphQL.Types.Version;

namespace Marketplace.Api.GraphQL;

[QueryType]
[GraphQLDescription("Queries for products, pricing choices, currencies, and Marketplace API settings.")]
public class RootQuery(IVersionService versionService)
{
    [GraphQLDescription("Maximum time in seconds that resource availability can be held while card payment is completed.")]
    public int DefaultMaxAllowedResourcesLockTimePaidViaCard => Constants.DefaultMaxAllowedResourcesLockTimePaidViaCard;

    [GraphQLDescription("Maximum time in seconds that resource availability can be held while bank transfer payment is completed.")]
    public int DefaultMaxAllowedResourcesLockTimePaidViaBankTransfer => Constants.DefaultMaxAllowedResourcesLockTimePaidViaBankTransfer;

    [GraphQLDescription("Lists the units available for displaying durations.")]
    public IEnumerable<DurationDisplayUnitDetails> DurationDisplayUnits =>
    [
        new()
        {
            Type = DurationDisplayUnit.Minutes,
            Name = DurationDisplayUnit.Minutes.ToDurationDisplayUnitName(),
        },
        new()
        {
            Type = DurationDisplayUnit.Hours,
            Name = DurationDisplayUnit.Hours.ToDurationDisplayUnitName(),
        },
    ];

    [GraphQLDescription("Lists the fulfillment types available for product pricing.")]
    public IEnumerable<ProductPricingFulfillmentTypeDetails> ProductPricingFulfillmentTypes =>
    [
        new()
        {
            Type = ProductPricingFulfillmentType.Reservation,
            Name = ProductPricingFulfillmentType.Reservation.ToProductPricingFulfillmentTypeName(),
        },
        new()
        {
            Type = ProductPricingFulfillmentType.Entitlement,
            Name = ProductPricingFulfillmentType.Entitlement.ToProductPricingFulfillmentTypeName(),
        },
    ];

    [GraphQLDescription("Lists the membership terms available for recurring product pricing.")]
    public IEnumerable<MembershipTermDetails> MembershipTerms =>
    [
        new()
        {
            Type = MembershipTerm.Daily,
            Name = MembershipTerm.Daily.ToMembershipTermName(),
        },
        new()
        {
            Type = MembershipTerm.Weekly,
            Name = MembershipTerm.Weekly.ToMembershipTermName(),
        },
        new()
        {
            Type = MembershipTerm.Fortnightly,
            Name = MembershipTerm.Fortnightly.ToMembershipTermName(),
        },
        new()
        {
            Type = MembershipTerm.Monthly,
            Name = MembershipTerm.Monthly.ToMembershipTermName(),
        },
        new()
        {
            Type = MembershipTerm.TwoMonths,
            Name = MembershipTerm.TwoMonths.ToMembershipTermName(),
        },
        new()
        {
            Type = MembershipTerm.Quarterly,
            Name = MembershipTerm.Quarterly.ToMembershipTermName(),
        },
        new()
        {
            Type = MembershipTerm.FourMonths,
            Name = MembershipTerm.FourMonths.ToMembershipTermName(),
        },
        new()
        {
            Type = MembershipTerm.FiveMonths,
            Name = MembershipTerm.FiveMonths.ToMembershipTermName(),
        },
        new()
        {
            Type = MembershipTerm.SixMonths,
            Name = MembershipTerm.SixMonths.ToMembershipTermName(),
        },
        new()
        {
            Type = MembershipTerm.Yearly,
            Name = MembershipTerm.Yearly.ToMembershipTermName(),
        },
    ];

    [GraphQLDescription("Lists the billing modes available for product pricing.")]
    public IEnumerable<ProductPricingBillingModeDetails> ProductPricingBillingModes =>
    [
        new()
        {
            Type = ProductPricingBillingMode.Upfront,
            Name = ProductPricingBillingMode.Upfront.ToProductPricingBillingModeName(),
        },
        new()
        {
            Type = ProductPricingBillingMode.InArrears,
            Name = ProductPricingBillingMode.InArrears.ToProductPricingBillingModeName(),
        },
    ];

    [GraphQLDescription("Lists the payment methods supported by Marketplace products.")]
    public IEnumerable<PaymentMethodTypeDetails> PaymentMethods =>
    [
        new()
        {
            Type = PaymentMethod.Card,
            Name = PaymentMethod.Card.ToPaymentMethodName(),
        },
        new()
        {
            Type = PaymentMethod.BankTransfer,
            Name = PaymentMethod.BankTransfer.ToPaymentMethodName(),
        },
    ];

    [GraphQLDescription("Lists the cancellation policy types available for product pricing.")]
    public IEnumerable<ProductPricingCancellationTypeDetails> ProductPricingCancellationTypes =>
    [
        new()
        {
            Type = ProductPricingCancellationPolicyType.NoCancellation,
            Name = ProductPricingCancellationPolicyType.NoCancellation.ToProductPricingCancellationPolicyTypeName(),
        },
        new()
        {
            Type = ProductPricingCancellationPolicyType.FullRefundBeforeCutoff,
            Name = ProductPricingCancellationPolicyType.FullRefundBeforeCutoff.ToProductPricingCancellationPolicyTypeName(),
        },
        new()
        {
            Type = ProductPricingCancellationPolicyType.TieredRefund,
            Name = ProductPricingCancellationPolicyType.TieredRefund.ToProductPricingCancellationPolicyTypeName(),
        },
    ];

    [GraphQLDescription("Lists the types of products available in Marketplace.")]
    public IEnumerable<ProductTypeDetails> ProductTypes =>
    [
        new()
        {
            Type = ProductType.Resource,
            Name = ProductType.Resource.ToProductTypeName(),
        },
        new()
        {
            Type = ProductType.Event,
            Name = ProductType.Event.ToProductTypeName(),
        },
    ];

    [GraphQLDescription("Returns the deployed Marketplace API version.")]
    public Version MarketplaceVersion()
    {
        var version = versionService.GetVersion();

        return new Version
        {
            Major = version.Major,
            Minor = version.Minor,
            Build = version.Build,
            Revision = version.Revision,
        };
    }

    [GraphQLDescription("Lists the currencies supported for product pricing.")]
    public IEnumerable<CurrencyDetails> Currencies() =>
    [
        new()
        {
            Type = Currency.Nzd,
            Name = Currency.Nzd.ToCurrencyName(),
        },
        new()
        {
            Type = Currency.Usd,
            Name = Currency.Usd.ToCurrencyName(),
        },
    ];
}
