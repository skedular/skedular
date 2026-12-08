using HotChocolate;

namespace Api.Shared.Services.Models;

[GraphQLDescription("Contact people, email addresses, and phone numbers for a location.")]
public record ContactDetails(
    [property: GraphQLDescription("Names or details of people to contact about the location.")]
    IReadOnlyList<string>? ContactPeople,
    [property: GraphQLDescription("Email addresses for location contacts.")]
    IReadOnlyList<string>? ContactEmails,
    [property: GraphQLDescription("Phone numbers for location contacts.")]
    IReadOnlyList<string>? ContactPhones);
