using Api.Shared.Services.Models;
using HotChocolate;

namespace Marketplace.Api.GraphQL.Product;

[GraphQLName("MembershipTermDetails")]
[GraphQLDescription("A recurring membership term and its display label.")]
public class MembershipTermDetails
{
    [GraphQLName("type")]
    [GraphQLDescription("Membership term used for recurring pricing.")]
    public MembershipTerm Type { get; set; }

    [GraphQLName("name")]
    [GraphQLDescription("Human-readable membership term label.")]
    public string Name { get; set; } = string.Empty;
}
