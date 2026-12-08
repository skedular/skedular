using Enterprise.Shared.GraphQL.Types;
using HotChocolate;

namespace Customer.Api.GraphQL.Customer;

[GraphQLName("CustomerIdentity")]
[GraphQLDescription("An identity-provider account linked to a customer.")]
public class CustomerIdentity : Node
{
    [GraphQLName("email")]
    [GraphQLDescription("The email address associated with this identity-provider account.")]
    public string? Email { get; set; }

    [GraphQLName("verified")]
    [GraphQLDescription("Whether the identity provider has verified the email address.")]
    public bool Verified { get; set; }
}
