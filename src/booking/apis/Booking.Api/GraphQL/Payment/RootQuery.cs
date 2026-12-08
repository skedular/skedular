using Api.Shared.Services.Models;
using HotChocolate;
using HotChocolate.Types;

namespace Booking.Api.GraphQL.Payment;

[QueryType]
[GraphQLDescription("Queries for bookings, refunds, entitlements, subscriptions, payments, and resource availability.")]
public class RootQuery
{
    [GraphQLDescription("Lists payment methods supported for bookings.")]
    public IEnumerable<PaymentMethodTypeDetails> PaymentMethodTypes() =>
    [
        new()
        {
            Type = PaymentMethod.Card,
            Name = PaymentMethodConstants.Card.ToPaymentMethodName(),
        },
        new()
        {
            Type = PaymentMethod.BankTransfer,
            Name = PaymentMethodConstants.BankTransfer.ToPaymentMethodName(),
        },
    ];


    [GraphQLDescription("Lists the available booking payment statuses.")]
    public IEnumerable<PaymentStatusDetails> PaymentStatuses() =>
    [
        new()
        {
            Type = PaymentStatus.Pending,
            Name = PaymentStatusConstants.Pending.ToPaymentStatusName(),
        },
        new()
        {
            Type = PaymentStatus.Rejected,
            Name = PaymentStatusConstants.Rejected.ToPaymentStatusName(),
        },
        new()
        {
            Type = PaymentStatus.Confirmed,
            Name = PaymentStatusConstants.Confirmed.ToPaymentStatusName(),
        },
        new()
        {
            Type = PaymentStatus.Expired,
            Name = PaymentStatusConstants.Expired.ToPaymentStatusName(),
        },
        new()
        {
            Type = PaymentStatus.RecordNeverCreated,
            Name = PaymentStatusConstants.RecordNeverCreated.ToPaymentStatusName(),
        },
        new()
        {
            Type = PaymentStatus.NoPaymentRequired,
            Name = PaymentStatusConstants.NoPaymentRequired.ToPaymentStatusName(),
        },
    ];
}
