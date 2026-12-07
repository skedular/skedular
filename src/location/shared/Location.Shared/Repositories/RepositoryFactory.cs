using Enterprise.Shared.Database;
using Enterprise.Shared.Random;
using Location.Shared.Database;
using Microsoft.EntityFrameworkCore;
using TimeProvider = System.TimeProvider;

namespace Location.Shared.Repositories;

public interface IRepositoryFactory
{
    LocationDbContext DbContext { get; }
    IUnitOfWork UnitOfWork { get; }
    ILocationPhysicalAddressRepository LocationPhysicalAddressRepository { get; }
    ICustomerRepository CustomerRepository { get; }
    IDailyDeskCountRecordingRepository DailyDeskCountRecordingRepository { get; }
    IDailyRoomCountRecordingRepository DailyRoomCountRecordingRepository { get; }
    IDailyBookingCountRecordingRepository DailyBookingCountRecordingRepository { get; }
    IDailyDeskBookingCountRecordingRepository DailyDeskBookingCountRecordingRepository { get; }
    IDailyRoomBookingCountRecordingRepository DailyRoomBookingCountRecordingRepository { get; }
    ILocationBookingRecordingRepository LocationBookingRecordingRepository { get; }
    IResourceRepository ResourceRepository { get; }
    IIdentityRepository IdentityRepository { get; }
    IApiKeyCredentialRepository ApiKeyCredentialRepository { get; }
    ILocationRepository LocationRepository { get; }
    IOrganizationMemberRepository OrganizationMemberRepository { get; }
    IOrganizationRepository OrganizationRepository { get; }
    IOrganizationTagRepository OrganizationTagRepository { get; }
    IOrganizationSsoSettingRepository OrganizationSsoSettingRepository { get; }
    IFloorPlanRepository FloorPlanRepository { get; }
    IResourcePositionRepository ResourcePositionRepository { get; }
    IProductRepository ProductRepository { get; }
    IProductVersionRepository ProductVersionRepository { get; }
    IPrecomputedLocationProductRepository PrecomputedLocationProductRepository { get; }
    IDailyResourceAvailabilitySnapshotRepository DailyResourceAvailabilitySnapshotRepository { get; }
    ILocationRestrictedInformationRepository LocationRestrictedInformationRepository { get; }
    ILocationBookingAccessRepository LocationBookingAccessRepository { get; }
}

public class RepositoryFactory : RepositoryFactoryBase<LocationDbContext>, IRepositoryFactory
{
    public RepositoryFactory(IDbContextFactory<LocationDbContext> dbContextFactory, TimeProvider timeProvider, IRandomHelper randomHelper)
    {
        _dbContext = dbContextFactory.CreateDbContext();

        LocationPhysicalAddressRepository = new LocationPhysicalAddressRepository(_dbContext, timeProvider);
        CustomerRepository = new CustomerRepository(_dbContext, timeProvider);
        DailyDeskCountRecordingRepository = new DailyDeskCountRecordingRepository(_dbContext, timeProvider);
        DailyRoomCountRecordingRepository = new DailyRoomCountRecordingRepository(_dbContext, timeProvider);
        DailyBookingCountRecordingRepository = new DailyBookingCountRecordingRepository(_dbContext, timeProvider);
        DailyDeskBookingCountRecordingRepository = new DailyDeskBookingCountRecordingRepository(_dbContext, timeProvider);
        DailyRoomBookingCountRecordingRepository = new DailyRoomBookingCountRecordingRepository(_dbContext, timeProvider);
        LocationBookingRecordingRepository = new LocationBookingRecordingRepository(_dbContext, timeProvider);
        ResourceRepository = new ResourceRepository(_dbContext, timeProvider);
        IdentityRepository = new IdentityRepository(_dbContext, timeProvider);
        ApiKeyCredentialRepository = new ApiKeyCredentialRepository(_dbContext, timeProvider, randomHelper);
        LocationRepository = new LocationRepository(_dbContext, timeProvider);
        OrganizationMemberRepository = new OrganizationMemberRepository(_dbContext, timeProvider);
        OrganizationRepository = new OrganizationRepository(_dbContext, timeProvider);
        OrganizationTagRepository = new OrganizationTagRepository(_dbContext, timeProvider);
        OrganizationSsoSettingRepository = new OrganizationSsoSettingRepository(_dbContext, timeProvider);
        FloorPlanRepository = new FloorPlanRepository(_dbContext, timeProvider);
        ResourcePositionRepository = new ResourcePositionRepository(_dbContext, timeProvider);
        ProductRepository = new ProductRepository(_dbContext, timeProvider);
        ProductVersionRepository = new ProductVersionRepository(_dbContext, timeProvider);
        PrecomputedLocationProductRepository = new PrecomputedLocationProductRepository(_dbContext, timeProvider);
        DailyResourceAvailabilitySnapshotRepository = new DailyResourceAvailabilitySnapshotRepository(_dbContext, timeProvider);
        LocationRestrictedInformationRepository = new LocationRestrictedInformationRepository(_dbContext, timeProvider);
        LocationBookingAccessRepository = new LocationBookingAccessRepository(_dbContext, timeProvider);
    }

    public ILocationPhysicalAddressRepository LocationPhysicalAddressRepository { get; }
    public ICustomerRepository CustomerRepository { get; }
    public IDailyDeskCountRecordingRepository DailyDeskCountRecordingRepository { get; }
    public IDailyRoomCountRecordingRepository DailyRoomCountRecordingRepository { get; }
    public IDailyBookingCountRecordingRepository DailyBookingCountRecordingRepository { get; }
    public IDailyDeskBookingCountRecordingRepository DailyDeskBookingCountRecordingRepository { get; }
    public IDailyRoomBookingCountRecordingRepository DailyRoomBookingCountRecordingRepository { get; }
    public ILocationBookingRecordingRepository LocationBookingRecordingRepository { get; }
    public IResourceRepository ResourceRepository { get; }
    public IIdentityRepository IdentityRepository { get; }
    public IApiKeyCredentialRepository ApiKeyCredentialRepository { get; }
    public ILocationRepository LocationRepository { get; }
    public IOrganizationMemberRepository OrganizationMemberRepository { get; }
    public IOrganizationRepository OrganizationRepository { get; }
    public IOrganizationTagRepository OrganizationTagRepository { get; }
    public IOrganizationSsoSettingRepository OrganizationSsoSettingRepository { get; }
    public IFloorPlanRepository FloorPlanRepository { get; }
    public IResourcePositionRepository ResourcePositionRepository { get; }
    public IProductRepository ProductRepository { get; }
    public IProductVersionRepository ProductVersionRepository { get; }
    public IPrecomputedLocationProductRepository PrecomputedLocationProductRepository { get; }
    public IDailyResourceAvailabilitySnapshotRepository DailyResourceAvailabilitySnapshotRepository { get; }
    public ILocationRestrictedInformationRepository LocationRestrictedInformationRepository { get; }
    public ILocationBookingAccessRepository LocationBookingAccessRepository { get; }
}
