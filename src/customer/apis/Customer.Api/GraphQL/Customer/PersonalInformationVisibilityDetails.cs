using Api.Shared.Services.Models;
using HotChocolate;

namespace Customer.Api.GraphQL.Customer;

[GraphQLName("PersonalInformationVisibilityDetails")]
[GraphQLDescription("A personal-information visibility option and its display name.")]
public class PersonalInformationVisibilityDetails
{
    [GraphQLName("type")]
    [GraphQLDescription("The visibility choice identifier.")]
    public PersonalInformationVisibility Type { get; set; }

    [GraphQLName("name")]
    [GraphQLDescription("The display label for this visibility choice.")]
    public string Name { get; set; } = string.Empty;
}
