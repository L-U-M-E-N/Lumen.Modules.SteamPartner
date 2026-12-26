using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lumen.Modules.SteamPartner.Data.Migrations;

/// <inheritdoc />
public partial class _20261226171945_RemoveLegacyTables : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "PackagesSales",
            schema: "steampartner");

        migrationBuilder.DropTable(
            name: "WishlistActions",
            schema: "steampartner");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "PackagesSales",
            schema: "steampartner",
            columns: table => new
            {
                Date = table.Column<DateOnly>(type: "date", nullable: false),
                BundleId = table.Column<int>(type: "integer", nullable: false),
                ProductId = table.Column<long>(type: "bigint", nullable: false),
                Type = table.Column<string>(type: "text", nullable: false),
                Platform = table.Column<string>(type: "text", nullable: false),
                CountryCode = table.Column<string>(type: "text", nullable: false),
                SalePrice = table.Column<decimal>(type: "numeric", nullable: false),
                BasePrice = table.Column<decimal>(type: "numeric", nullable: false),
                BundleName = table.Column<string>(type: "text", nullable: true),
                ChargebackAndReturns = table.Column<int>(type: "integer", nullable: false),
                Country = table.Column<string>(type: "text", nullable: true),
                Currency = table.Column<string>(type: "text", nullable: true),
                Game = table.Column<string>(type: "text", nullable: true),
                GrossUnits = table.Column<int>(type: "integer", nullable: false),
                NetUnits = table.Column<int>(type: "integer", nullable: false),
                ProductName = table.Column<string>(type: "text", nullable: true),
                Region = table.Column<string>(type: "text", nullable: true),
                Tag = table.Column<string>(type: "text", nullable: true),
                USDChargebackAndReturns = table.Column<decimal>(type: "numeric", nullable: false),
                USDGrossSteamSales = table.Column<decimal>(type: "numeric", nullable: false),
                USDNetSteamSales = table.Column<decimal>(type: "numeric", nullable: false),
                USDVATTaxes = table.Column<decimal>(type: "numeric", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PackagesSales", x => new { x.Date, x.BundleId, x.ProductId, x.Type, x.Platform, x.CountryCode, x.SalePrice });
            });

        migrationBuilder.CreateTable(
            name: "WishlistActions",
            schema: "steampartner",
            columns: table => new
            {
                Date = table.Column<DateOnly>(type: "date", nullable: false),
                Game = table.Column<string>(type: "text", nullable: false),
                Adds = table.Column<int>(type: "integer", nullable: false),
                Deletes = table.Column<int>(type: "integer", nullable: false),
                Gifts = table.Column<int>(type: "integer", nullable: false),
                PurchasesAndActivations = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WishlistActions", x => new { x.Date, x.Game });
            });
    }
}
