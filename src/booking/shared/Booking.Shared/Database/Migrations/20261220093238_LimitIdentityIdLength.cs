using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Booking.Shared.Database.Migrations;

/// <inheritdoc />
public partial class _20261220093238_LimitIdentityIdLength : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "Id",
            table: "Identity",
            type: "character varying(100)",
            maxLength: 100,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(200)",
            oldMaxLength: 200);

        migrationBuilder.AlterColumn<string>(
            name: "IdentityId",
            table: "ApiKeyCredential",
            type: "character varying(100)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(200)");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "Id",
            table: "Identity",
            type: "character varying(200)",
            maxLength: 200,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(100)",
            oldMaxLength: 100);

        migrationBuilder.AlterColumn<string>(
            name: "IdentityId",
            table: "ApiKeyCredential",
            type: "character varying(200)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(100)");
    }
}
