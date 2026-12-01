using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Booking.Shared.Database.Migrations;

/// <inheritdoc />
public partial class _20261201095818_ScopeStripePriceUniquenessToStripeProduct : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_StripePrice_StripeAccountId_ProductPricingId_UnitAmount_Cur~",
            table: "StripePrice");

        migrationBuilder.CreateIndex(
            name: "IX_StripePrice_StripeAccountId_StripeProductId_ProductPricingI~",
            table: "StripePrice",
            columns: new[] { "StripeAccountId", "StripeProductId", "ProductPricingId", "UnitAmount", "Currency", "MembershipTerm", "BillingMode", "IsTaxInclusive", "IsRecurring" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_StripePrice_StripeAccountId_StripeProductId_ProductPricingI~",
            table: "StripePrice");

        migrationBuilder.CreateIndex(
            name: "IX_StripePrice_StripeAccountId_ProductPricingId_UnitAmount_Cur~",
            table: "StripePrice",
            columns: new[] { "StripeAccountId", "ProductPricingId", "UnitAmount", "Currency", "MembershipTerm", "BillingMode", "IsTaxInclusive", "IsRecurring" },
            unique: true);
    }
}
