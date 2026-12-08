using Api.Shared.Services.Models;
using HotChocolate;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("BookingChannelDetails")]
[GraphQLDescription("Booking channel value and display label.")]
public class BookingChannelDetails
{
    [GraphQLDescription("Channel through which the booking channel was created.")]
    [GraphQLName("channel")]
    public BookingChannel Channel { get; set; }


    [GraphQLDescription("Display name shown for the booking channel.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;
}
