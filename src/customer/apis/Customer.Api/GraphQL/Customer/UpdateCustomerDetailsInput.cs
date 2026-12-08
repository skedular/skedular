using Api.Shared.Services.Models;
using Customer.Api.Models;
using HotChocolate;

namespace Customer.Api.GraphQL.Customer;

[GraphQLName("UpdateCustomerDetailsInput")]
[GraphQLDescription("The customer identifier and profile fields selected for update.")]
public class UpdateCustomerDetailsInput
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("The client-provided identifier echoed in the mutation payload, if supplied.")]
    public string? ClientMutationId { get; set; }

    [GraphQLName("id")]
    [GraphQLDescription("The identifier of the customer to update.")]
    public string Id { get; set; } = string.Empty;

    [GraphQLName("fieldsToUpdate")]
    [GraphQLDescription("The profile or billing fields that should be changed.")]
    public HashSet<CustomerDetailsPatchField> FieldsToUpdate { get; set; } = [];

    [GraphQLName("timezone")]
    [GraphQLDescription("The replacement time zone for the customer.")]
    public string? Timezone { get; set; }

    [GraphQLName("designation")]
    [GraphQLDescription("The replacement professional designation for the customer.")]
    public string? Designation { get; set; }

    [GraphQLName("title")]
    [GraphQLDescription("The replacement title for the customer.")]
    public string? Title { get; set; }

    [GraphQLName("name")]
    [GraphQLDescription("The replacement display name for the customer.")]
    public string? Name { get; set; }

    [GraphQLName("givenName")]
    [GraphQLDescription("The replacement given name for the customer.")]
    public string? GivenName { get; set; }

    [GraphQLName("middleName")]
    [GraphQLDescription("The replacement middle name for the customer.")]
    public string? MiddleName { get; set; }

    [GraphQLName("familyName")]
    [GraphQLDescription("The replacement family name for the customer.")]
    public string? FamilyName { get; set; }

    [GraphQLName("phoneNumber")]
    [GraphQLDescription("The replacement phone number for the customer.")]
    public string? PhoneNumber { get; set; }

    [GraphQLName("personalInformationVisibility")]
    [GraphQLDescription("The replacement visibility choice for personal information.")]
    public PersonalInformationVisibility PersonalInformationVisibility { get; set; }
}
