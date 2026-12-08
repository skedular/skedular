using Api.Shared.Services.Models;
using Customer.Shared.Models;
using HotChocolate;

namespace Customer.Api.Models;

[GraphQLName("CustomerDetailsPatchField")]
[GraphQLDescription("Customer profile fields that can be selected for a partial update.")]
public enum CustomerDetailsPatchField
{
    [GraphQLDescription("The customer's preferred time zone.")]
    Timezone,

    [GraphQLDescription("The customer's professional designation.")]
    Designation,

    [GraphQLDescription("The customer's title.")]
    Title,

    [GraphQLDescription("The customer's display name.")]
    Name,

    [GraphQLDescription("The customer's given name.")]
    GivenName,

    [GraphQLDescription("The customer's middle name.")]
    MiddleName,

    [GraphQLDescription("The customer's family name.")]
    FamilyName,

    [GraphQLDescription("The customer's phone number.")]
    PhoneNumber,

    [GraphQLDescription("The customer's personal-information visibility setting.")]
    PersonalInformationVisibility,
}

[GraphQLName("CustomerBillingDetailsPatchField")]
[GraphQLDescription("Billing fields that can be selected for a partial update.")]
public enum CustomerBillingDetailsPatchField
{
    [GraphQLDescription("The company name used for billing.")]
    CompanyName,

    [GraphQLDescription("The billing contact email address.")]
    Email,

    [GraphQLDescription("The billing address fields.")]
    BillingAddress,
}

public record CustomerDetailsPatchRequest(
    IReadOnlySet<CustomerDetailsPatchField> FieldsToUpdate,
    string? Timezone,
    string? Designation,
    string? Title,
    string? Name,
    string? GivenName,
    string? MiddleName,
    string? FamilyName,
    string? PhoneNumber,
    PersonalInformationVisibility PersonalInformationVisibility);

public record CustomerBillingDetailsPatchRequest(
    CustomerBillingDetails BillingDetails,
    IReadOnlySet<CustomerBillingDetailsPatchField> FieldsToUpdate);

public enum CustomerIdentityPatchField
{
    Email,
    EmailVerified,
}

public record CustomerIdentityPatchRequest(
    Identity Identity,
    IReadOnlySet<CustomerIdentityPatchField> FieldsToUpdate);
