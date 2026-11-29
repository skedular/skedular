using Api.Shared.Services.Models;
using Enterprise.Shared.Database;
using Enterprise.Shared.Random;
using Enterprise.Shared.UnitTesting.Assertions;
using Marketplace.Api.Services;
using Marketplace.Api.Services.Authorization;
using Marketplace.Shared.Mappers;
using Marketplace.Shared.Models;
using Marketplace.Shared.Publishers;
using Marketplace.Shared.Repositories;
using Marketplace.Shared.Services.Cache;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using Organization = Marketplace.Shared.Database.Entities.Organization;
using ProductEntity = Marketplace.Shared.Database.Entities.Product;
using VersionEntity = Marketplace.Shared.Database.Entities.ProductVersion;

namespace Marketplace.Api.UnitTests.Services.ProductServiceTests;

[Trait(CategoryNames.Key, CategoryNames.Unit)]
public class DuplicateAsyncShould
{
    [Theory]
    [AutoFakeItEasyData]
    public async Task Return_Committed_Copy_When_Cache_Refresh_Fails(
        [Frozen]
        IDbTransactionBuilder transactionBuilder,
        [Frozen]
        IRepositoryFactory repositoryFactory,
        [Frozen]
        IRandomHelper randomHelper,
        [Frozen]
        ICustomerService customerService,
        [Frozen]
        IOrganizationAuthorizationService authorization,
        [Frozen]
        IEntityMapper mapper,
        [Frozen]
        IMarketplaceOutboxPublisher publisher,
        [Frozen]
        ICachedProductService cachedProductService,
        [Frozen]
        ILogger<ProductService> logger,
        [Frozen]
        IProductRepository products,
        [Frozen]
        IProductVersionRepository versions,
        [Frozen]
        IUnitOfWork unitOfWork,
        [Frozen]
        IDbContextTransaction transaction,
        ProductService sut,
        string sourceId,
        string organizationId,
        string customerId,
        string versionId,
        string offerId,
        string productId,
        string title,
        CancellationToken cancellationToken)
    {
        var organization = new Organization
        {
            Id = organizationId,
        };
        var sourceVersion = new VersionEntity();
        var source = new ProductEntity
        {
            Id = sourceId,
            Organization = organization,
            ProductVersions = [sourceVersion],
        };
        var offer = ProductPricing.Empty("old-offer") with
        {
            Price = 42,
        };
        var version = new ProductVersion
        {
            ListingMetadata = ListingMetadata.Empty with
            {
                Title = title,
            },
            PricingOptions = [offer],
        };
        var copy = new ProductEntity
        {
            Id = productId,
            Organization = organization,
        };
        var copyVersion = new VersionEntity();
        var result = new Product
        {
            Id = productId,
        };
        A.CallTo(() => repositoryFactory.UnitOfWork).Returns(unitOfWork);
        A.CallTo(() => repositoryFactory.ProductRepository).Returns(products);
        A.CallTo(() => repositoryFactory.ProductVersionRepository).Returns(versions);
        A.CallTo(() => transactionBuilder.BeginTransactionAsync(unitOfWork, cancellationToken)).Returns(transaction);
        A.CallTo(() => customerService.GetCustomerAsync(cancellationToken)).Returns((new Customer
        {
            Id = customerId,
        }, new Shared.Database.Entities.Customer()));
        A.CallTo(() => products.GetByIdAsync(sourceId, cancellationToken)).Returns(source);
        A.CallTo(() => authorization.CanModifyProductAsync(organizationId, customerId, cancellationToken)).Returns(true);
        A.CallTo(() => mapper.MapTo(sourceVersion, source)).Returns(version);
        A.CallTo(() => randomHelper.Generate()).ReturnsNextFromSequence(versionId, offerId, productId);
        A.CallTo(() => mapper.MapTo(A<Product>.That.Matches(p => p.Id == productId && p.Inactive), organization)).Returns(copy);
        A.CallTo(() => mapper.MapTo(version, copy, sourceVersion.OrganizationTags)).Returns(copyVersion);
        A.CallTo(() => products.Add(copy)).Returns(copy);
        A.CallTo(() => mapper.MapTo(copy)).Returns(result);
        A.CallTo(() => cachedProductService.UpdateByIdAsync(productId, cancellationToken)).Throws(new InvalidOperationException());

        var actual = await sut.DuplicateAsync(sourceId, cancellationToken);

        actual.Id.ShouldBe(productId);
        version.Id.ShouldBe(versionId);
        version.ListingMetadata.Title.ShouldBe(title + " - Copy");
        version.PricingOptions.Single().ShouldBe(offer with
        {
            Id = offerId,
        });
        A.CallTo(() => versions.Add(copyVersion)).MustHaveHappenedOnceExactly();
        A.CallTo(() => publisher.PublishProducts(A<IReadOnlyList<Product>>._, unitOfWork)).MustHaveHappenedOnceExactly();
        A.CallTo(() => unitOfWork.SaveChangesAsync(cancellationToken)).MustHaveHappenedOnceExactly();
        A.CallTo(() => transaction.CommitAsync(cancellationToken)).MustHaveHappenedOnceExactly();
        A.CallTo(() => cachedProductService.UpdateByIdAsync(productId, cancellationToken)).MustHaveHappenedOnceExactly();
        LogAssertions.ACallToLog(logger, LogLevel.Warning)
            .Where(call => call.GetArgument<IReadOnlyList<KeyValuePair<string, object>>>(2)!.ToString()!
                .Contains("cache could not be refreshed"))
            .MustHaveHappenedOnceExactly();
    }
}
