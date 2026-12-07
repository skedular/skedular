using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Customer.Shared.Database.Migrations;

/// <inheritdoc />
public partial class _20261205222721_AddCustomerApiKeyCredentials : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Kind",
            table: "Identity",
            type: "character varying(20)",
            maxLength: 20,
            nullable: false,
            defaultValue: "PROVIDER");

        migrationBuilder.CreateTable(
            name: "ApiKeyCredential",
            columns: table => new
            {
                Id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                IdentityId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                PublicKeyId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                EncryptedSecret = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: false),
                Verifier = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                Label = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                ExpiresAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                RevokedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ModifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ApiKeyCredential", x => x.Id);
                table.ForeignKey(
                    name: "FK_ApiKeyCredential_Identity_IdentityId",
                    column: x => x.IdentityId,
                    principalTable: "Identity",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Identity_Kind",
            table: "Identity",
            column: "Kind");

        migrationBuilder.CreateIndex(
            name: "IX_ApiKeyCredential_CreatedAt",
            table: "ApiKeyCredential",
            column: "CreatedAt");

        migrationBuilder.CreateIndex(
            name: "IX_ApiKeyCredential_IdentityId",
            table: "ApiKeyCredential",
            column: "IdentityId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ApiKeyCredential_ModifiedAt",
            table: "ApiKeyCredential",
            column: "ModifiedAt");

        migrationBuilder.CreateIndex(
            name: "IX_ApiKeyCredential_PublicKeyId",
            table: "ApiKeyCredential",
            column: "PublicKeyId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ApiKeyCredential_Verifier",
            table: "ApiKeyCredential",
            column: "Verifier",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ApiKeyCredential");

        migrationBuilder.DropIndex(
            name: "IX_Identity_Kind",
            table: "Identity");

        migrationBuilder.DropColumn(
            name: "Kind",
            table: "Identity");
    }
}
