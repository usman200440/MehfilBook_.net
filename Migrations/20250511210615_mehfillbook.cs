using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FYP__MehfilBook_.Migrations
{
    public partial class mehfillbook : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "banquets",
                columns: table => new
                {
                    b_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BanquetName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Capacity = table.Column<int>(type: "int", nullable: false),
                    isActive = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tax = table.Column<int>(type: "int", nullable: false),
                    rates = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_banquets", x => x.b_id);
                    table.ForeignKey(
                        name: "FK_banquets_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "discountCoupons",
                columns: table => new
                {
                    CouponID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DiscountValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    isValid = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_discountCoupons", x => x.CouponID);
                });

            migrationBuilder.CreateTable(
                name: "packages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    person = table.Column<int>(type: "int", nullable: false),
                    price = table.Column<int>(type: "int", nullable: false),
                    Tax = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_packages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_packages_Users_UserID",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "banquetImages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Banquet_Id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_banquetImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_banquetImages_banquets_Banquet_Id",
                        column: x => x.Banquet_Id,
                        principalTable: "banquets",
                        principalColumn: "b_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "foods",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    food_name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    qty = table.Column<int>(type: "int", nullable: false),
                    packageId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_foods", x => x.id);
                    table.ForeignKey(
                        name: "FK_foods_packages_packageId",
                        column: x => x.packageId,
                        principalTable: "packages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "quotations",
                columns: table => new
                {
                    QuotationID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerID = table.Column<int>(type: "int", nullable: false),
                    BanquetID = table.Column<int>(type: "int", nullable: false),
                    PackageID = table.Column<int>(type: "int", nullable: true),
                    CouponID = table.Column<int>(type: "int", nullable: true),
                    EventDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuestsCount = table.Column<int>(type: "int", nullable: false),
                    Banquet_Tax = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Vendor_Tax = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_quotations", x => x.QuotationID);
                    table.ForeignKey(
                        name: "FK_quotations_banquets_BanquetID",
                        column: x => x.BanquetID,
                        principalTable: "banquets",
                        principalColumn: "b_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_quotations_discountCoupons_CouponID",
                        column: x => x.CouponID,
                        principalTable: "discountCoupons",
                        principalColumn: "CouponID",
                        onDelete: ReferentialAction.NoAction);  // Changed to NoAction
                    table.ForeignKey(
                        name: "FK_quotations_packages_PackageID",
                        column: x => x.PackageID,
                        principalTable: "packages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);  // Changed to NoAction
                    table.ForeignKey(
                        name: "FK_quotations_Users_CustomerID",
                        column: x => x.CustomerID,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);  // Changed to NoAction
                });

            migrationBuilder.CreateTable(
                name: "saleOrders",
                columns: table => new
                {
                    OrderID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuotationID = table.Column<int>(type: "int", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FinalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_saleOrders", x => x.OrderID);
                    table.ForeignKey(
                        name: "FK_saleOrders_quotations_QuotationID",
                        column: x => x.QuotationID,
                        principalTable: "quotations",
                        principalColumn: "QuotationID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "invoices",
                columns: table => new
                {
                    InvoiceID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderID = table.Column<int>(type: "int", nullable: false),
                    InvoiceDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RemainingAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaidStatus = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_invoices", x => x.InvoiceID);
                    table.ForeignKey(
                        name: "FK_invoices_saleOrders_OrderID",
                        column: x => x.OrderID,
                        principalTable: "saleOrders",
                        principalColumn: "OrderID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_banquetImages_Banquet_Id",
                table: "banquetImages",
                column: "Banquet_Id");

            migrationBuilder.CreateIndex(
                name: "IX_banquets_UserId",
                table: "banquets",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_foods_packageId",
                table: "foods",
                column: "packageId");

            migrationBuilder.CreateIndex(
                name: "IX_invoices_OrderID",
                table: "invoices",
                column: "OrderID");

            migrationBuilder.CreateIndex(
                name: "IX_packages_UserID",
                table: "packages",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_quotations_BanquetID",
                table: "quotations",
                column: "BanquetID");

            migrationBuilder.CreateIndex(
                name: "IX_quotations_CouponID",
                table: "quotations",
                column: "CouponID");

            migrationBuilder.CreateIndex(
                name: "IX_quotations_CustomerID",
                table: "quotations",
                column: "CustomerID");

            migrationBuilder.CreateIndex(
                name: "IX_quotations_PackageID",
                table: "quotations",
                column: "PackageID");

            migrationBuilder.CreateIndex(
                name: "IX_saleOrders_QuotationID",
                table: "saleOrders",
                column: "QuotationID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "banquetImages");

            migrationBuilder.DropTable(
                name: "foods");

            migrationBuilder.DropTable(
                name: "invoices");

            migrationBuilder.DropTable(
                name: "saleOrders");

            migrationBuilder.DropTable(
                name: "quotations");

            migrationBuilder.DropTable(
                name: "banquets");

            migrationBuilder.DropTable(
                name: "discountCoupons");

            migrationBuilder.DropTable(
                name: "packages");
        }
    }
}
