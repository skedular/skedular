using Enterprise.Shared.GraphQL.Types;
using HotChocolate;

namespace Organization.Api.GraphQL.Organization;

[GraphQLName("OrganizationIndustryMainCategoryReferenceDetails")]
[GraphQLDescription("Organization industry main category reference value and display label.")]
public class OrganizationIndustryMainCategoryReferenceDetails : Node
{
    [GraphQLDescription("Display name shown for the organization industry main category reference.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;


    [GraphQLDescription("Sub categories for the organization industry main category reference.")]
    [GraphQLName("subCategories")]
    public IEnumerable<OrganizationIndustrySubCategoryReferenceDetails> SubCategories { get; set; } = [];
}
