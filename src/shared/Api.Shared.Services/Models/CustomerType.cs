using HotChocolate;

namespace Api.Shared.Services.Models;

[GraphQLDescription("The customer account category, distinguishing a guest from a registered user.")]
public enum CustomerType
{
    [GraphQLDescription("A guest customer who has not registered an account.")]
    Guest,

    [GraphQLDescription("A customer with a registered account.")]
    Registered,
}

public static class CustomerTypeConstants
{
    public const string Guest = "GUEST";
    public const string Registered = "REGISTERED";
}

public static class CustomerTypeExtensions
{
    extension(CustomerType? src)
    {
        public string? ToNullableCustomerType() =>
            src is null
                ? null
                : src switch
                {
                    CustomerType.Guest => CustomerTypeConstants.Guest,
                    CustomerType.Registered => CustomerTypeConstants.Registered,
                    _ => throw new ArgumentOutOfRangeException(nameof(src), src,
                        $"Unexpected value for {nameof(src)}: {src}. Update enum mapping or caller input."),
                };
    }

    extension(CustomerType src)
    {
        public string ToCustomerType() =>
            src switch
            {
                CustomerType.Guest => CustomerTypeConstants.Guest,
                CustomerType.Registered => CustomerTypeConstants.Registered,
                _ => throw new ArgumentOutOfRangeException(nameof(src), src,
                    $"Unexpected value for {nameof(src)}: {src}. Update enum mapping or caller input."),
            };
    }

    extension(string? src)
    {
        public CustomerType? ToNullableCustomerType() =>
            src is null
                ? null
                : src switch
                {
                    CustomerTypeConstants.Guest => CustomerType.Guest,
                    CustomerTypeConstants.Registered => CustomerType.Registered,
                    _ => throw new ArgumentOutOfRangeException(nameof(src), src,
                        $"Unexpected value for {nameof(src)}: {src}. Update enum mapping or caller input."),
                };
    }

    extension(string src)
    {
        public CustomerType ToCustomerType() =>
            src switch
            {
                CustomerTypeConstants.Guest => CustomerType.Guest,
                CustomerTypeConstants.Registered => CustomerType.Registered,
                _ => throw new ArgumentOutOfRangeException(nameof(src), src,
                    $"Unexpected value for {nameof(src)}: {src}. Update enum mapping or caller input."),
            };
    }
}
