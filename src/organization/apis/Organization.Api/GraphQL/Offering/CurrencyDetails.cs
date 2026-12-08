using Api.Shared.Services.Models;
using HotChocolate;
using HotChocolate.Types.Composite;

namespace Organization.Api.GraphQL.Offering;

[GraphQLName("CurrencyDetails")]
[Shareable]
[GraphQLDescription("Detailed information about currency.")]
public class CurrencyDetails
{
    [GraphQLDescription("Classification used to distinguish this currency.")]
    [GraphQLName("type")]
    public Currency Type { get; set; }


    [GraphQLDescription("Display name shown for the currency.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;
}
