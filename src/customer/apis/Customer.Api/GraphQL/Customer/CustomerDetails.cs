using Api.Shared.Services.Models;
using Customer.Api.GraphQL.Payment;
using Customer.Api.Mappers;
using Customer.Api.Services;
using Enterprise.Shared;
using Enterprise.Shared.GraphQL.Types;
using HotChocolate;
using HotChocolate.Types;
using HotChocolate.Types.Composite;
using CustomerBillingDetails = Customer.Api.GraphQL.Billing.CustomerBillingDetails;

namespace Customer.Api.GraphQL.Customer;

[GraphQLName("CustomerDetails")]
[GraphQLDescription("A customer's profile, organization preferences, contact details, and payment methods.")]
[EntityKey("id")]
public class CustomerDetails : Node
{
    [GraphQLName("createdAt")]
    [GraphQLDescription("When the customer profile was created.")]
    public DateTimeOffset CreatedAt { get; set; }

    [GraphQLName("email")]
    [GraphQLDescription("The customer's primary email address, if available.")]
    public string? Email { get; set; }

    [GraphQLName("emails")]
    [GraphQLDescription("Email addresses associated with the customer's identity providers.")]
    public IEnumerable<string> Emails { get; set; } = [];

    [GraphQLName("identities")]
    [GraphQLDescription("Identity-provider accounts linked to the customer.")]
    public IEnumerable<CustomerIdentity> Identities { get; set; } = [];

    [GraphQLName("designation")]
    [GraphQLDescription("The customer's professional designation, if provided.")]
    public string? Designation { get; set; }

    [GraphQLName("title")]
    [GraphQLDescription("The customer's preferred title, if provided.")]
    public string? Title { get; set; }

    [GraphQLName("name")]
    [GraphQLDescription("The customer's display name.")]
    public string? Name { get; set; }

    [GraphQLName("givenName")]
    [GraphQLDescription("The customer's given name.")]
    public string? GivenName { get; set; }

    [GraphQLName("middleName")]
    [GraphQLDescription("The customer's middle name, if provided.")]
    public string? MiddleName { get; set; }

    [GraphQLName("familyName")]
    [GraphQLDescription("The customer's family name.")]
    public string? FamilyName { get; set; }

    [GraphQLName("photoUrl")]
    [GraphQLDescription("The URL of the customer's profile photo.")]
    public string? PhotoUrl { get; set; }

    [GraphQLName("photoUrl24")]
    [GraphQLDescription("The profile photo URL sized to 24 pixels.")]
    public string? PhotoUrl24 { get; set; }

    [GraphQLName("photoUrl32")]
    [GraphQLDescription("The profile photo URL sized to 32 pixels.")]
    public string? PhotoUrl32 { get; set; }

    [GraphQLName("photoUrl48")]
    [GraphQLDescription("The profile photo URL sized to 48 pixels.")]
    public string? PhotoUrl48 { get; set; }

    [GraphQLName("photoUrl72")]
    [GraphQLDescription("The profile photo URL sized to 72 pixels.")]
    public string? PhotoUrl72 { get; set; }

    [GraphQLName("photoUrl192")]
    [GraphQLDescription("The profile photo URL sized to 192 pixels.")]
    public string? PhotoUrl192 { get; set; }

    [GraphQLName("photoUrl512")]
    [GraphQLDescription("The profile photo URL sized to 512 pixels.")]
    public string? PhotoUrl512 { get; set; }

    [GraphQLName("timezone")]
    [GraphQLDescription("The customer's preferred time zone.")]
    public string? Timezone { get; set; }

    [GraphQLName("locale")]
    [GraphQLDescription("The customer's preferred language and regional format.")]
    public string? Locale { get; set; }

    [GraphQLName("phoneNumber")]
    [GraphQLDescription("The customer's phone number, if provided.")]
    public string? PhoneNumber { get; set; }

    [GraphQLName("type")]
    [GraphQLDescription("Whether the customer is a guest or a registered user.")]
    public CustomerType Type { get; set; }

    [GraphQLName("isOnboardingDone")]
    [GraphQLDescription("Whether the customer has completed the required onboarding steps.")]
    public bool IsOnboardingDone { get; set; }

    [GraphQLName("defaultOrganizationId")]
    public string? DefaultOrganizationId { get; set; }

    [GraphQLName("defaultOrganizationCustomDomain")]
    public string? DefaultOrganizationCustomDomain { get; set; }

    [GraphQLName("preferredLocationIds")]
    public IEnumerable<string> PreferredLocationIds { get; set; } = [];

    [GraphQLName("preferredZones")]
    [GraphQLDescription("Organization zones the customer has selected as preferred.")]
    public IEnumerable<OrganizationTagDetails> PreferredZones { get; set; } = [];

    [GraphQLName("preferredCustomTags")]
    [GraphQLDescription("Custom organization tags the customer has selected as preferred.")]
    public IEnumerable<OrganizationTagDetails> PreferredCustomTags { get; set; } = [];

    [GraphQLName("preferredResourceIds")]
    public IEnumerable<string> PreferredResourceIds { get; set; } = [];

    [GraphQLName("favouriteLocationIds")]
    public IEnumerable<string> FavouriteLocationIds { get; set; } = [];

    [GraphQLName("personalInformationVisibility")]
    [GraphQLDescription("The customer's selected visibility for personal information.")]
    public PersonalInformationVisibilityDetails PersonalInformationVisibility { get; set; } = new();

    [GraphQLDescription("Whether the customer has a saved payment method attached.")]
    [UseResolverScope]
    public async Task<bool> HasAttachedPaymentMethodAsync(
        [Parent]
        CustomerDetails customer,
        [Service]
        IPaymentService paymentService,
        [Service]
        IGraphQlMapper graphQlMapper,
        CancellationToken cancellationToken) =>
        await paymentService.HasAttachedPaymentMethodAsync(customer.Id, cancellationToken);

    [GraphQLDescription("Saved payment methods available to the customer.")]
    [UseResolverScope]
    public async Task<IEnumerable<CustomerPaymentMethod>> PaymentMethodsAsync(
        [Parent]
        CustomerDetails customer,
        [Service]
        IPaymentService paymentService,
        [Service]
        IGraphQlMapper graphQlMapper,
        CancellationToken cancellationToken) =>
        graphQlMapper.MapTo(await paymentService.GetPaymentMethodsAsync(customer.Id, cancellationToken));

    [GraphQLDescription("Billing contact and address details for the customer.")]
    [UseResolverScope]
    public async Task<CustomerBillingDetails?> BillingDetailsAsync(
        [Parent]
        CustomerDetails customer,
        [Service]
        IBillingService billingService,
        [Service]
        IGraphQlMapper graphQlMapper,
        CancellationToken cancellationToken) =>
        graphQlMapper.MapToGraphQl(await billingService.GetBillingAsync(customer.Id, cancellationToken));
}

[ObjectType<CustomerDetails>]
public static partial class CustomerDetailsType
{
    static partial void Configure(IObjectTypeDescriptor<CustomerDetails> descriptor)
    {
        descriptor.Ignore(item => item.DefaultOrganizationId);
        descriptor.Ignore(item => item.DefaultOrganizationCustomDomain);
        descriptor.Ignore(item => item.PreferredLocationIds);
        descriptor.Ignore(item => item.PreferredResourceIds);
        descriptor.Ignore(item => item.FavouriteLocationIds);
    }

    [GraphQLDescription("The customer's default organization, if one has been selected.")]
    public static OrganizationDetails? GetOrganization([Parent] CustomerDetails item) => string.IsNullOrWhiteSpace(item.DefaultOrganizationId)
        ? null
        : new OrganizationDetails(item.DefaultOrganizationId, item.DefaultOrganizationCustomDomain.ToSafeString());

    [GraphQLDescription("Locations the customer has selected as preferred.")]
    public static IEnumerable<LocationDetails> GetPreferredLocations([Parent] CustomerDetails item) =>
        item.PreferredLocationIds.Select(id => new LocationDetails(id));

    [GraphQLDescription("Resources the customer has selected as preferred.")]
    public static IEnumerable<ResourceDetails> GetPreferredResources([Parent] CustomerDetails item) =>
        item.PreferredResourceIds.Select(id => new ResourceDetails(id));

    [GraphQLDescription("Locations the customer has marked as favorites.")]
    public static IEnumerable<LocationDetails> GetFavouriteLocations([Parent] CustomerDetails item) =>
        item.FavouriteLocationIds.Select(id => new LocationDetails(id));
}
