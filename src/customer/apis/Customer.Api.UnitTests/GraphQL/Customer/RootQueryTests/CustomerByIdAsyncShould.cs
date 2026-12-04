using Api.Shared.Services;
using Customer.Api.GraphQL.Customer;
using Customer.Api.Mappers;
using Customer.Api.Services;

namespace Customer.Api.UnitTests.GraphQL.Customer.RootQueryTests;

[Trait(CategoryNames.Key, CategoryNames.Unit)]
public class CustomerByIdAsyncShould
{
    [Theory]
    [AutoFakeItEasyData]
    public async Task ApplyCustomerVisibilityWhenResolvingFederatedCustomer(
        [Frozen]
        IGraphQlMapper mapper,
        ICustomerService customerService,
        RootQuery sut,
        Shared.Models.Customer customer,
        CustomerDetails expected,
        string customerId,
        CancellationToken cancellationToken)
    {
        A.CallTo(() => customerService.GetByIdAsync(customerId, false, cancellationToken)).Returns(customer);
        A.CallTo(() => mapper.MapTo(customer)).Returns(expected);

        var result = await sut.CustomerByIdAsync(customerId, customerService, cancellationToken);

        result.ShouldBe(expected);
        A.CallTo(() => customerService.GetByIdAsync(customerId, false, cancellationToken)).MustHaveHappenedOnceExactly();
    }

    [Theory]
    [AutoFakeItEasyData]
    public async Task ReturnNullWhenCustomerIsMissing(
        ICustomerService customerService,
        RootQuery sut,
        string customerId,
        CancellationToken cancellationToken)
    {
        A.CallTo(() => customerService.GetByIdAsync(customerId, false, cancellationToken)).ThrowsAsync(new CustomerNotFound());

        var result = await sut.CustomerByIdAsync(customerId, customerService, cancellationToken);

        result.ShouldBeNull();
    }
}
