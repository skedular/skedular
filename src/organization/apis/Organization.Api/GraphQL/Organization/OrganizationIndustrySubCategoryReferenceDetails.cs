using Enterprise.Shared.GraphQL.Types;
using HotChocolate;

namespace Organization.Api.GraphQL.Organization;

[GraphQLName("OrganizationIndustrySubCategoryReferenceDetails")]
[GraphQLDescription("Organization industry sub category reference value and display label.")]
public class OrganizationIndustrySubCategoryReferenceDetails : Node
{
    [GraphQLDescription("Display name shown for the organization industry sub category reference.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;


    [GraphQLDescription("Main category name for the organization industry sub category reference.")]
    [GraphQLName("mainCategoryName")]
    public string MainCategoryName { get; set; } = string.Empty;
}
