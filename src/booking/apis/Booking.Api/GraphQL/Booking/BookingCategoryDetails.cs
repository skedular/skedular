using Api.Shared.Services.Models;
using HotChocolate;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("BookingCategoryDetails")]
[GraphQLDescription("Booking category value and display label.")]
public class BookingCategoryDetails
{
    [GraphQLDescription("Category assigned to the booking category.")]
    [GraphQLName("category")]
    public BookingCategory Category { get; set; }


    [GraphQLDescription("Display name shown for the booking category.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;
}
