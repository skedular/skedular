using Booking.Api.GraphQL.Booking;
using Booking.Api.GraphQL.RecurringBooking;
using Booking.Api.Mappers;
using Booking.Api.Services;
using HotChocolate;
using HotChocolate.Types;

namespace Booking.Api.GraphQL.Payment;

[MutationType]
[GraphQLDescription("Operations that manage bookings, refunds, entitlements, subscriptions, and payment state.")]
public class RootMutation(IGraphQlMapper graphQlMapper)
{
    [UseResolverScope]
    [GraphQLDescription("Confirms booking payment.")]
    public async Task<BookingPayload> ConfirmBookingPaymentAsync(
        [GraphQLDescription("Input values for this operation.")]
        ConfirmBookingPaymentInput input,
        [Service]
        IBookingPaymentService bookingPaymentService,
        CancellationToken cancellationToken)
    {
        var booking = await bookingPaymentService.ConfirmPaymentAsync(input.Id, cancellationToken);

        return new BookingPayload
        {
            ClientMutationId = input.ClientMutationId,
            Booking = graphQlMapper.MapTo(booking),
        };
    }

    [UseResolverScope]
    [GraphQLDescription("Rejects booking payment.")]
    public async Task<BookingPayload> RejectBookingPaymentAsync(
        [GraphQLDescription("Input values for this operation.")]
        RejectBookingPaymentInput input,
        [Service]
        IBookingPaymentService bookingPaymentService,
        CancellationToken cancellationToken)
    {
        var booking = await bookingPaymentService.RejectPaymentAsync(input.Id, cancellationToken);

        return new BookingPayload
        {
            ClientMutationId = input.ClientMutationId,
            Booking = graphQlMapper.MapTo(booking),
        };
    }

    [UseResolverScope]
    [GraphQLDescription("Marks the related payment as not required.")]
    public async Task<BookingPayload> MakeBookingPaymentNotRequiredAsync(
        [GraphQLDescription("Input values for this operation.")]
        MakeBookingPaymentNotRequiredInput input,
        [Service]
        IBookingPaymentService bookingPaymentService,
        CancellationToken cancellationToken)
    {
        var booking = await bookingPaymentService.MakePaymentNotRequiredAsync(input.Id, cancellationToken);

        return new BookingPayload
        {
            ClientMutationId = input.ClientMutationId,
            Booking = graphQlMapper.MapTo(booking),
        };
    }

    [UseResolverScope]
    [GraphQLDescription("Confirms recurring booking payment.")]
    public async Task<RecurringBookingPayload> ConfirmRecurringBookingPaymentAsync(
        [GraphQLDescription("Input values for this operation.")]
        ConfirmRecurringBookingPaymentInput input,
        [Service]
        IRecurringBookingPaymentService recurringBookingPaymentService,
        CancellationToken cancellationToken)
    {
        var recurringBooking = await recurringBookingPaymentService.ConfirmPaymentAsync(input.Id, cancellationToken);

        return new RecurringBookingPayload
        {
            ClientMutationId = input.ClientMutationId,
            RecurringBooking = graphQlMapper.MapTo(recurringBooking)!,
        };
    }

    [UseResolverScope]
    [GraphQLDescription("Rejects recurring booking payment.")]
    public async Task<RecurringBookingPayload> RejectRecurringBookingPaymentAsync(
        [GraphQLDescription("Input values for this operation.")]
        RejectRecurringBookingPaymentInput input,
        [Service]
        IRecurringBookingPaymentService recurringBookingPaymentService,
        CancellationToken cancellationToken)
    {
        var recurringBooking = await recurringBookingPaymentService.RejectPaymentAsync(input.Id, cancellationToken);

        return new RecurringBookingPayload
        {
            ClientMutationId = input.ClientMutationId,
            RecurringBooking = graphQlMapper.MapTo(recurringBooking)!,
        };
    }

    [UseResolverScope]
    [GraphQLDescription("Marks the related payment as not required.")]
    public async Task<RecurringBookingPayload> MakeRecurringBookingPaymentNotRequiredAsync(
        [GraphQLDescription("Input values for this operation.")]
        MakeRecurringBookingPaymentNotRequiredInput input,
        [Service]
        IRecurringBookingPaymentService recurringBookingPaymentService,
        CancellationToken cancellationToken)
    {
        var recurringBooking = await recurringBookingPaymentService.MakePaymentNotRequiredAsync(input.Id, cancellationToken);

        return new RecurringBookingPayload
        {
            ClientMutationId = input.ClientMutationId,
            RecurringBooking = graphQlMapper.MapTo(recurringBooking)!,
        };
    }
}
