using System.Diagnostics;
using Api.Shared.Services.Models;
using Booking.Shared.Database;
using Booking.Shared.Models;
using Enterprise.Shared.Database;
using Enterprise.Shared.Database.PostgreSql;
using Enterprise.Shared.Pagination;
using Enterprise.Shared.Time;
using HotChocolate.Types.Pagination;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Extensions.Logging;
using StripeCheckoutSession = Booking.Shared.Database.Entities.StripeCheckoutSession;

namespace Booking.Shared.Repositories;

public interface IBookingRepository : IRepository<Database.Entities.Booking>
{
    Task<Database.Entities.Booking?> GetByIdAsync(string id, CancellationToken cancellationToken);
    Task<Database.Entities.Booking?> GetByMarketplaceBookingIdAsync(string marketplaceBookingId, CancellationToken cancellationToken);
    Task<IReadOnlyList<Database.Entities.Booking>> GetByIdsMinimalAsync(IReadOnlyList<string> ids, CancellationToken cancellationToken);
    Task<IReadOnlyList<Database.Entities.Booking>> GetByIdsWithValidMarketplaceAsync(IReadOnlyList<string> ids, CancellationToken cancellationToken);

    Task<IReadOnlyList<Database.Entities.Booking>> GetByIdsForGraphQlBatchAsync(
        IReadOnlyCollection<string> ids,
        CancellationToken cancellationToken);

    Task<Database.Entities.Booking?> GetByIdUntrackedAsync(string id, CancellationToken cancellationToken);

    Task<IReadOnlyList<Database.Entities.Booking>> GetFutureConfirmedMarketplaceBookingsByLocationIdAsync(
        string locationId,
        DateTimeOffset from,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<Database.Entities.Booking>> GetByRecurringBookingIdAsync(
        string recurringBookingId,
        DateTimeOffset from,
        DateTimeOffset? until,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<Database.Entities.Booking>> GetByRecurringBookingIdUntrackedAsync(
        string recurringBookingId,
        DateTimeOffset from,
        DateTimeOffset? until,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<Database.Entities.Booking>> GetAllUntrackedAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<Database.Entities.Booking>> GetInArrearsByOrganizationBeforeAsync(
        string organizationId,
        DateTimeOffset startInclusive,
        DateTimeOffset endExclusive,
        CancellationToken cancellationToken);

    Database.Entities.Booking Add(Database.Entities.Booking booking);
    Database.Entities.Booking Update(Database.Entities.Booking booking);
    Database.Entities.Booking Remove(Database.Entities.Booking booking);

    Task<(PaginatedInfo, IReadOnlyList<Edge<Database.Entities.Booking>>, int)> GetPaginatedBookingsUntrackedAsync(
        PaginationInputParam paginationInputParam,
        BookingSearchCriteria searchCriteria,
        IReadOnlyList<BookingOrder> orderByFields,
        BookingAccessScope? accessScope,
        CancellationToken cancellationToken);
}

public static class BookingExtensions
{
    extension(IQueryable<Database.Entities.Booking> originalQuery)
    {
        public IIncludableQueryable<Database.Entities.Booking, StripeCheckoutSession?> AddSingleBookingMinimumDependentObjects(bool isTracked) =>
            (isTracked ? originalQuery.AsTracking() : originalQuery.AsNoTrackingWithIdentityResolution())
            .Include(query => query.InvolvedCustomers)
            .Include(query => query.InvolvedOrganizations)
            .Include(query => query.InvolvedLocations)
            .ThenInclude(query => query.Organization)
            .Include(query => query.InvolvedTeams)
            .Include(query => query.InvolvedResources)
            .ThenInclude(query => query.OrganizationTags.Where(tag => !tag.DeletedAt.HasValue))
            .Include(query => query.CreatedByCustomer)
            .Include(query => query.LastModifiedByCustomer)
            .Include(query => query.DeletedByCustomer)
            .Include(query => query.RecurringBooking)
            .ThenInclude(query => query!.MarketplaceBooking)
            .ThenInclude(query => query!.PaidByCustomer)
            .Include(query => query.RecurringBooking)
            .ThenInclude(query => query!.MarketplaceBooking)
            .ThenInclude(query => query!.PaidByOrganization)
            .Include(query => query.RecurringBooking)
            .ThenInclude(query => query!.MarketplaceBooking)
            .ThenInclude(query => query!.ProductVersion)
            .ThenInclude(query => query.Product)
            .ThenInclude(query => query.Organization)
            .Include(query => query.RecurringBooking)
            .ThenInclude(query => query!.MarketplaceBooking)
            .ThenInclude(query => query!.StripeCheckoutSession)
            .Include(query => query.RecurringBooking)
            .ThenInclude(query => query!.MarketplaceBookingSubscription)
            .Include(query => query.RecurringBooking)
            .ThenInclude(query => query!.RequestedResources)
            .Include(query => query.MarketplaceBooking)
            .ThenInclude(query => query!.PaidByCustomer)
            .Include(query => query.MarketplaceBooking)
            .ThenInclude(query => query!.PaidByOrganization)
            .Include(query => query.MarketplaceBooking)
            .ThenInclude(query => query!.ProductVersion)
            .ThenInclude(query => query.Product)
            .ThenInclude(query => query.Organization)
            .Include(query => query.MarketplaceBooking)
            .ThenInclude(query => query!.StripeCheckoutSession);

        public IIncludableQueryable<Database.Entities.Booking, StripeCheckoutSession?> AddSingleBookingDependentObjects(bool isTracked) =>
            (isTracked ? originalQuery.AsTracking() : originalQuery.AsNoTrackingWithIdentityResolution())
            .Include(query => query.ResourceBookingSlots.Where(resourceBookingSlot => !resourceBookingSlot.Resource.DeletedAt.HasValue))
            .ThenInclude(query => query.Customers)
            .Include(query => query.ResourceBookingSlots.Where(resourceBookingSlot => !resourceBookingSlot.Resource.DeletedAt.HasValue))
            .ThenInclude(query => query.Resource)
            .ThenInclude(query => query.OrganizationTags.Where(tag => !tag.DeletedAt.HasValue))
            .Include(query => query.ResourceBookingSlots.Where(resourceBookingSlot => !resourceBookingSlot.Resource.DeletedAt.HasValue))
            .ThenInclude(query => query.Resource)
            .ThenInclude(query => query.Location)
            .ThenInclude(query => query!.Organization)
            .Include(query => query.InvolvedCustomers)
            .ThenInclude(query => query.Identities)
            .Include(query => query.InvolvedOrganizations)
            .Include(query => query.InvolvedLocations)
            .ThenInclude(query => query.Organization)
            .Include(query => query.InvolvedTeams)
            .Include(query => query.InvolvedResources)
            .ThenInclude(query => query.OrganizationTags.Where(tag => !tag.DeletedAt.HasValue))
            .Include(query => query.CreatedByCustomer)
            .Include(query => query.LastModifiedByCustomer)
            .Include(query => query.DeletedByCustomer)
            .Include(query => query.RecurringBooking)
            .ThenInclude(query => query!.MarketplaceBooking)
            .ThenInclude(query => query!.PaidByCustomer)
            .Include(query => query.RecurringBooking)
            .ThenInclude(query => query!.MarketplaceBooking)
            .ThenInclude(query => query!.PaidByOrganization)
            .Include(query => query.RecurringBooking)
            .ThenInclude(query => query!.MarketplaceBooking)
            .ThenInclude(query => query!.ProductVersion)
            .ThenInclude(query => query.Product)
            .ThenInclude(query => query.Organization)
            .Include(query => query.RecurringBooking)
            .ThenInclude(query => query!.MarketplaceBooking)
            .ThenInclude(query => query!.StripeCheckoutSession)
            .Include(query => query.RecurringBooking)
            .ThenInclude(query => query!.MarketplaceBookingSubscription)
            .Include(query => query.MarketplaceBooking)
            .ThenInclude(query => query!.PaidByCustomer)
            .Include(query => query.MarketplaceBooking)
            .ThenInclude(query => query!.PaidByOrganization)
            .Include(query => query.MarketplaceBooking)
            .ThenInclude(query => query!.ProductVersion)
            .ThenInclude(query => query.Product)
            .ThenInclude(query => query.Organization)
            .Include(query => query.MarketplaceBooking)
            .ThenInclude(query => query!.StripeCheckoutSession);

        public IQueryable<Database.Entities.Booking> AddSearchCriteria(
            BookingSearchCriteria searchCriteria,
            TimeProvider timeProvider,
            BookingAccessScope? accessScope)
        {
            originalQuery = originalQuery.Where(item => !item.DeletedAt.HasValue);

            if (searchCriteria.IncludeFutureBookingsOnly is not null && searchCriteria.IncludeFutureBookingsOnly.Value)
            {
                originalQuery = originalQuery.Where(item => item.From >= timeProvider.GetUtcNow().StartOfDay());
            }

            if (searchCriteria.FromGt is not null)
            {
                originalQuery = originalQuery.Where(item => item.From > searchCriteria.FromGt);
            }

            if (searchCriteria.FromGte is not null)
            {
                originalQuery = originalQuery.Where(item => item.From >= searchCriteria.FromGte);
            }

            if (searchCriteria.FromLt is not null)
            {
                originalQuery = originalQuery.Where(item => item.From < searchCriteria.FromLt);
            }

            if (searchCriteria.FromLte is not null)
            {
                originalQuery = originalQuery.Where(item => item.From <= searchCriteria.FromLte);
            }

            if (searchCriteria.ToGt is not null)
            {
                originalQuery = originalQuery.Where(item => item.Until > searchCriteria.ToGt);
            }

            if (searchCriteria.ToGte is not null)
            {
                originalQuery = originalQuery.Where(item => item.Until >= searchCriteria.ToGte);
            }

            if (searchCriteria.ToLt is not null)
            {
                originalQuery = originalQuery.Where(item => item.Until < searchCriteria.ToLt);
            }

            if (searchCriteria.ToLte is not null)
            {
                originalQuery = originalQuery.Where(item => item.Until <= searchCriteria.ToLte);
            }

            if (searchCriteria.CustomerIds.Count != 0)
            {
                originalQuery = originalQuery.Where(item => item.InvolvedCustomers.Any(customer =>
                    !customer.DeletedAt.HasValue && searchCriteria.CustomerIds.Contains(customer.Id)));
            }

            if (searchCriteria.RecurringBookingIds.Count != 0)
            {
                originalQuery = originalQuery.Where(item =>
                    item.RecurringBooking != null && searchCriteria.RecurringBookingIds.Contains(item.RecurringBooking.Id));
            }

            if (!string.IsNullOrWhiteSpace(searchCriteria.EntitlementId))
            {
                originalQuery = originalQuery.Where(item =>
                    item.MarketplaceBooking != null && item.MarketplaceBooking.EntitlementId == searchCriteria.EntitlementId);
            }

            if (searchCriteria.Category is not null)
            {
                originalQuery = originalQuery.Where(item => item.Category == searchCriteria.Category.Value.ToBookingCategory());
            }

            if (searchCriteria.Channel is not null)
            {
                originalQuery = originalQuery.Where(item => item.Channel == searchCriteria.Channel.Value.ToBookingChannel());
            }

            if (searchCriteria.PaymentStatuses.Count != 0)
            {
                originalQuery = originalQuery.Where(item =>
                    item.MarketplaceBooking != null && searchCriteria.PaymentStatuses.Select(paymentStatus => paymentStatus.ToPaymentStatus())
                        .Contains(item.MarketplaceBooking.PaymentStatus));
            }

            if (!string.IsNullOrWhiteSpace(searchCriteria.OrganizationId))
            {
                originalQuery = originalQuery.Where(item => item.InvolvedOrganizations.Any(organization =>
                    !organization.DeletedAt.HasValue && organization.Id == searchCriteria.OrganizationId));
            }

            if (!string.IsNullOrWhiteSpace(searchCriteria.OrganizationCustomDomain))
            {
                originalQuery = originalQuery.Where(item => item.InvolvedOrganizations.Any(organization =>
                    !organization.DeletedAt.HasValue &&
                    organization.CustomDomain != null &&
                    organization.CustomDomain == searchCriteria.OrganizationCustomDomain));
            }

            if (searchCriteria.LocationIds.Count != 0)
            {
                originalQuery = originalQuery.Where(item => item.InvolvedLocations.Any(location =>
                    !location.DeletedAt.HasValue && searchCriteria.LocationIds.Contains(location.Id)));
            }

            if (searchCriteria.TeamIds.Count != 0)
            {
                originalQuery = originalQuery.Where(item =>
                    item.InvolvedTeams.Any(team => !team.DeletedAt.HasValue && searchCriteria.TeamIds.Contains(team.Id)));
            }

            if (!string.IsNullOrWhiteSpace(searchCriteria.NotesContains))
            {
                originalQuery =
                    originalQuery.Where(item => item.Notes != null && EF.Functions.ILike(item.Notes, $"%{searchCriteria.NotesContains}%"));
            }

            if (!string.IsNullOrWhiteSpace(searchCriteria.NameContains))
            {
                originalQuery = originalQuery.Where(item =>
                    item.InvolvedCustomers.Any(customer => (customer.Name != null &&
                                                            EF.Functions.ILike(customer.Name, $"%{searchCriteria.NameContains}%")) ||
                                                           (customer.GivenName != null &&
                                                            EF.Functions.ILike(customer.GivenName, $"%{searchCriteria.NameContains}%")) ||
                                                           (customer.MiddleName != null &&
                                                            EF.Functions.ILike(customer.MiddleName, $"%{searchCriteria.NameContains}%")) ||
                                                           (customer.FamilyName != null &&
                                                            EF.Functions.ILike(customer.FamilyName, $"%{searchCriteria.NameContains}%"))));
            }

            if (accessScope is not null &&
                (accessScope.OrganizationIds.Count != 0 || accessScope.LocationIds.Count != 0 || accessScope.TeamIds.Count != 0))
            {
                originalQuery = originalQuery.Where(item =>
                    (accessScope.OrganizationIds.Count != 0 && item.InvolvedOrganizations.Any(organization =>
                        !organization.DeletedAt.HasValue && accessScope.OrganizationIds.Contains(organization.Id))) ||
                    (accessScope.LocationIds.Count != 0 && item.InvolvedLocations.Any(location =>
                        !location.DeletedAt.HasValue && accessScope.LocationIds.Contains(location.Id))) ||
                    (accessScope.TeamIds.Count != 0 &&
                     item.InvolvedTeams.Any(team => !team.DeletedAt.HasValue && accessScope.TeamIds.Contains(team.Id))));
            }

            return originalQuery;
        }
    }
}

public class BookingRepository(BookingDbContext dbContext, TimeProvider timeProvider, ILogger<BookingRepository> logger)
    : RepositoryBase<BookingDbContext, Database.Entities.Booking>(dbContext, timeProvider), IBookingRepository
{
    public async Task<Database.Entities.Booking?> GetByIdAsync(string id, CancellationToken cancellationToken) =>
        await DbContext.Booking
            .AddSingleBookingDependentObjects(true)
            .FirstOrDefaultAsync(query => query.Id == id, cancellationToken);

    public async Task<Database.Entities.Booking?> GetByMarketplaceBookingIdAsync(string marketplaceBookingId, CancellationToken cancellationToken) =>
        await DbContext.Booking
            .AsNoTracking()
            .FirstOrDefaultAsync(query => query.MarketplaceBooking != null && query.MarketplaceBooking.Id == marketplaceBookingId, cancellationToken);

    public async Task<IReadOnlyList<Database.Entities.Booking>>
        GetByIdsMinimalAsync(IReadOnlyList<string> ids, CancellationToken cancellationToken) =>
        await DbContext.Booking
            .Where(query => ids.Contains(query.Id))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Database.Entities.Booking>> GetByIdsWithValidMarketplaceAsync(
        IReadOnlyList<string> ids,
        CancellationToken cancellationToken) =>
        await DbContext.Booking
            .Where(query => ids.Contains(query.Id) && !query.DeletedAt.HasValue && query.MarketplaceBooking != null)
            .Include(query => query.MarketplaceBooking)
            .AsSingleQuery()
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Database.Entities.Booking>> GetByIdsForGraphQlBatchAsync(
        IReadOnlyCollection<string> ids,
        CancellationToken cancellationToken)
    {
        if (ids.Count == 0)
        {
            return [];
        }

        return await DbContext.Booking
            .AsNoTrackingWithIdentityResolution()
            .Include(booking => booking.InvolvedCustomers)
            .Include(booking => booking.InvolvedOrganizations)
            .Include(booking => booking.InvolvedTeams)
            .Include(booking => booking.DeletedByCustomer)
            .Include(booking => booking.MarketplaceBooking)
            .ThenInclude(marketplaceBooking => marketplaceBooking!.ProductVersion)
            .ThenInclude(productVersion => productVersion.Product)
            .ThenInclude(product => product.Organization)
            .Where(booking => ids.Contains(booking.Id))
            .ToListAsync(cancellationToken);
    }

    public async Task<Database.Entities.Booking?> GetByIdUntrackedAsync(string id, CancellationToken cancellationToken) =>
        await DbContext.Booking
            .AddSingleBookingMinimumDependentObjects(false)
            .FirstOrDefaultAsync(query => query.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Database.Entities.Booking>> GetFutureConfirmedMarketplaceBookingsByLocationIdAsync(
        string locationId,
        DateTimeOffset from,
        CancellationToken cancellationToken) =>
        await DbContext.Booking
            .Where(query => !query.DeletedAt.HasValue &&
                            query.From > from &&
                            query.MarketplaceBooking != null &&
                            query.MarketplaceBooking.PaymentStatus == PaymentStatusConstants.Confirmed &&
                            query.InvolvedLocations.Any(location => location.Id == locationId))
            .AddSingleBookingMinimumDependentObjects(true)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Database.Entities.Booking>> GetByRecurringBookingIdAsync(string recurringBookingId, DateTimeOffset from,
        DateTimeOffset? until, CancellationToken cancellationToken) =>
        await DbContext.Booking
            .Where(query => !query.DeletedAt.HasValue &&
                            query.From >= from &&
                            (!until.HasValue || query.Until <= until) &&
                            query.RecurringBooking != null && query.RecurringBooking.Id == recurringBookingId)
            .AddSingleBookingDependentObjects(true)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Database.Entities.Booking>> GetByRecurringBookingIdUntrackedAsync(
        string recurringBookingId,
        DateTimeOffset from,
        DateTimeOffset? until,
        CancellationToken cancellationToken) =>
        await DbContext.Booking
            .Where(query => !query.DeletedAt.HasValue &&
                            query.From >= from &&
                            (!until.HasValue || query.Until <= until) &&
                            query.RecurringBooking != null && query.RecurringBooking.Id == recurringBookingId)
            .AddSingleBookingDependentObjects(false)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Database.Entities.Booking>> GetAllUntrackedAsync(CancellationToken cancellationToken) =>
        await DbContext.Booking
            .AddSingleBookingDependentObjects(false)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Database.Entities.Booking>> GetInArrearsByOrganizationBeforeAsync(
        string organizationId,
        DateTimeOffset startInclusive,
        DateTimeOffset endExclusive,
        CancellationToken cancellationToken) =>
        await DbContext.Booking
            .Where(query =>
                !query.DeletedAt.HasValue &&
                query.From < endExclusive &&
                query.Until > startInclusive &&
                query.MarketplaceBooking != null &&
                query.MarketplaceBooking.BillingMode == ProductPricingBillingMode.InArrears.ToProductPricingBillingMode() &&
                query.InvolvedOrganizations.Any(organization => !organization.DeletedAt.HasValue && organization.Id == organizationId))
            .AddSingleBookingDependentObjects(true)
            .ToListAsync(cancellationToken);

    public Database.Entities.Booking Add(Database.Entities.Booking booking)
    {
        var now = TimeProvider.GetUtcNow();
        booking.CreatedAt = now;
        return DbContext.Booking.Add(booking).Entity;
    }

    public Database.Entities.Booking Update(Database.Entities.Booking booking)
    {
        var now = TimeProvider.GetUtcNow();
        booking.ModifiedAt = now;
        return DbContext.Booking.Update(booking).Entity;
    }

    public Database.Entities.Booking Remove(Database.Entities.Booking booking)
    {
        var now = TimeProvider.GetUtcNow();
        booking.DeletedAt = now;
        return DbContext.Booking.Update(booking).Entity;
    }

    public async Task<(PaginatedInfo, IReadOnlyList<Edge<Database.Entities.Booking>>, int)> GetPaginatedBookingsUntrackedAsync(
        PaginationInputParam paginationInputParam,
        BookingSearchCriteria searchCriteria,
        IReadOnlyList<BookingOrder> orderByFields,
        BookingAccessScope? accessScope,
        CancellationToken cancellationToken)
    {
        var diagnose = searchCriteria.UpcomingAtLocation || searchCriteria.LocationTimeZoneUnresolved;
        var mode = searchCriteria.LocationTimeZoneUnresolved ? "unresolved" : searchCriteria.UpcomingAtLocation ? "upcoming" : "standard";
        var elapsed = Stopwatch.StartNew();
        if (diagnose)
        {
            logger.LogInformation(
                "Booking pagination starting. Mode {Mode}, First {First}, Last {Last}, HasAfter {HasAfter}, HasBefore {HasBefore}, TraceId {TraceId}",
                mode, paginationInputParam.First, paginationInputParam.Last, paginationInputParam.After is not null,
                paginationInputParam.Before is not null, Activity.Current?.TraceId.ToString());
        }

        try
        {
            var query = DbContext.Booking.AddSearchCriteria(searchCriteria, TimeProvider, accessScope);
            if (diagnose)
            {
                query = query.TagWith("Booking.GetPaginatedBookingsUntrackedAsync " + mode);
                var now = TimeProvider.GetUtcNow();
                // No real-world time zone is more than one day away from UTC.
                query = query.Where(booking => booking.Until > now.AddDays(-1));
                var filters = BookingLocationTimeZoneFilter.Build(now);
                query = query.Where(searchCriteria.LocationTimeZoneUnresolved ? filters.Unresolved : filters.Upcoming);
                logger.LogInformation(
                    "Booking timezone filter built. Mode {Mode}, ElapsedMs {ElapsedMs}",
                    mode, elapsed.ElapsedMilliseconds);
            }

            (PaginatedInfo, IReadOnlyList<Edge<Database.Entities.Booking>>, int) page;
            if (searchCriteria.UpcomingAtLocation && !searchCriteria.LocationTimeZoneUnresolved)
            {
                var instantFields = GetLocationInstantPaginationFields();
                page = await query.AddSingleBookingMinimumDependentObjects(false)
                    .ToPaginatedAsync(paginationInputParam, instantFields, booking => booking.Id, cancellationToken);
            }
            else
            {
                page = await query.AddSingleBookingMinimumDependentObjects(false)
                    .ToPaginatedAsync(paginationInputParam, GetPaginationFields(orderByFields), cancellationToken);
            }

            if (diagnose)
            {
                logger.LogInformation(
                    "Booking pagination completed. Mode {Mode}, ElapsedMs {ElapsedMs}, TotalCount {TotalCount}, ReturnedCount {ReturnedCount}",
                    mode, elapsed.ElapsedMilliseconds, page.Item3, page.Item2.Count);
            }

            return page;
        }
        catch (Exception exception) when (diagnose && exception is OperationCanceledException)
        {
            logger.LogWarning(
                "Booking pagination canceled. Mode {Mode}, ElapsedMs {ElapsedMs}, TokenCanceled {TokenCanceled}",
                mode, elapsed.ElapsedMilliseconds, cancellationToken.IsCancellationRequested);
            throw;
        }
        catch (Exception exception) when (diagnose)
        {
            logger.LogWarning(exception, "Booking pagination failed. Mode {Mode}, ElapsedMs {ElapsedMs}", mode, elapsed.ElapsedMilliseconds);
            throw;
        }
    }

    internal static List<KeysetPaginationField<Database.Entities.Booking>> GetLocationInstantPaginationFields() =>
    [
        KeysetPaginationField<Database.Entities.Booking>.Create(
            "FromInstant",
            booking => BookingTimeZoneFunctions.ToInstant(
                booking.InvolvedLocations.Select(location => location.Timezone).FirstOrDefault() ?? "UTC", booking.From.DateTime),
            OrderDirection.Ascending),
    ];

    private static List<KeysetPaginationField<Database.Entities.Booking>> GetPaginationFields(IReadOnlyList<BookingOrder> orderByFields)
    {
        if (!orderByFields.Any())
        {
            return
            [
                KeysetPaginationField<Database.Entities.Booking>.Create(
                    nameof(Database.Entities.Booking.From),
                    query => query.From,
                    OrderDirection.Ascending),
            ];
        }

        return
        [
            .. orderByFields.Select(orderField => orderField.Field switch
            {
                BookingOrderField.From => KeysetPaginationField<Database.Entities.Booking>.Create(
                    nameof(Database.Entities.Booking.From),
                    query => query.From,
                    orderField.Direction),
                BookingOrderField.To => KeysetPaginationField<Database.Entities.Booking>.Create(
                    nameof(Database.Entities.Booking.Until),
                    query => query.Until,
                    orderField.Direction),
                BookingOrderField.Notes => KeysetPaginationField<Database.Entities.Booking>.Create(
                    nameof(Database.Entities.Booking.Notes),
                    query => query.Notes,
                    orderField.Direction),
                BookingOrderField.Category => KeysetPaginationField<Database.Entities.Booking>.Create(
                    nameof(Database.Entities.Booking.Category),
                    query => query.Category,
                    orderField.Direction),
                BookingOrderField.Channel => KeysetPaginationField<Database.Entities.Booking>.Create(
                    nameof(Database.Entities.Booking.Channel),
                    query => query.Channel,
                    orderField.Direction),
                _ => throw new ArgumentOutOfRangeException(null,
                    "Unexpected value encountered. Update enum mapping or caller input to include this case."),
            }),
        ];
    }
}
