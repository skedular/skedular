using Api.Shared.Services;
using Enterprise.Shared.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Booking.Shared.Database.Entities;

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
public class MarketplaceBookingSubscription : EntityBaseWithDeleted
{
    public DateTimeOffset StartedAt { get; set; }
    public DateTimeOffset? CancelledAt { get; set; }
    public DateTimeOffset? NextRenewalAt { get; set; }
    public string Status { get; set; }
    public bool AutoRenew { get; set; }
    public bool CancelAtPeriodEnd { get; set; }
    public bool CancellationPolicyOverridden { get; set; }
    public string? CancellationOverrideReason { get; set; }
    public string? StripeAccountId { get; set; }
    public string? StripeCustomerId { get; set; }
    public string? StripeSubscriptionId { get; set; }
    public string? StripePriceId { get; set; }
    public string? StripeSubscriptionStatus { get; set; }
    public DateTimeOffset? StripeCurrentPeriodEndsAt { get; set; }
    public bool StripeCancelAtPeriodEnd { get; set; }
    public ICollection<string> WeeklySelectedDays { get; set; } = [];

    public virtual ICollection<Customer> InvolvedCustomers { get; set; } = [];
    public virtual ICollection<Organization> InvolvedOrganizations { get; set; } = [];
    public virtual ICollection<Team> InvolvedTeams { get; set; } = [];
    public virtual ICollection<Resource> RequestedResources { get; set; } = [];
    public virtual Customer? CreatedByCustomer { get; set; }
    public virtual Customer? LastModifiedByCustomer { get; set; }
    public virtual Customer? DeletedByCustomer { get; set; }
    public virtual ProductVersion ProductVersion { get; set; }
    public virtual ICollection<RecurringBooking> RecurringBookings { get; set; } = [];
    public virtual MarketplaceBooking MarketplaceBooking { get; set; }
}

#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.

public class MarketplaceBookingSubscriptionConfiguration : IEntityTypeConfiguration<MarketplaceBookingSubscription>
{
    public void Configure(EntityTypeBuilder<MarketplaceBookingSubscription> builder)
    {
        builder.ConfigureEntityBaseWithDeleted();

        builder.Property(item => item.Status).HasMaxLength(Constants.MaxMarketplaceBookingSubscriptionStatusLength);
        builder.Property(item => item.AutoRenew);
        builder.Property(item => item.CancelAtPeriodEnd);
        builder.Property(item => item.StripeAccountId).HasMaxLength(Constants.MaxStripeConnectAccountIdLength);
        builder.Property(item => item.StripeCustomerId).HasMaxLength(Constants.StripeCustomerIdLength);
        builder.Property(item => item.StripeSubscriptionId).HasMaxLength(256);
        builder.Property(item => item.StripePriceId).HasMaxLength(Constants.MaxStripePriceIdLength);
        builder.Property(item => item.StripeSubscriptionStatus).HasMaxLength(64);
        builder.PrimitiveCollection(item => item.WeeklySelectedDays).HasColumnType("jsonb");
        builder.Property(item => item.CancellationOverrideReason).HasMaxLength(Constants.MaxDescriptionLength);

        builder.HasMany(item => item.InvolvedCustomers).WithMany(item => item.InvolvedMarketplaceBookingSubscription);
        builder.HasMany(item => item.InvolvedOrganizations).WithMany(item => item.InvolvedMarketplaceBookingSubscription);
        builder.HasMany(item => item.InvolvedTeams).WithMany(item => item.InvolvedMarketplaceBookingSubscription);
        builder.HasMany(item => item.RequestedResources).WithMany(item => item.RequestedByMarketplaceBookingSubscriptions);
        builder.HasOne(item => item.CreatedByCustomer).WithMany(item => item.CreatedMarketplaceBookingSubscriptions);
        builder.HasOne(item => item.LastModifiedByCustomer).WithMany(item => item.LastModifiedMarketplaceBookingSubscriptions);
        builder.HasOne(item => item.DeletedByCustomer).WithMany(item => item.DeletedMarketplaceBookingSubscriptions);
        builder.HasOne(item => item.ProductVersion).WithMany(item => item.MarketplaceBookingSubscriptions);

        builder.HasIndex(item => item.StartedAt);
        builder.HasIndex(item => item.CancelledAt);
        builder.HasIndex(item => item.NextRenewalAt);
        builder.HasIndex(item => item.Status);
        builder.HasIndex(item => new
        {
            item.StripeAccountId,
            item.StripeSubscriptionId,
        }).IsUnique();
    }
}
