using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FYP__MehfilBook_.Migrations
{
    public partial class mig2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Banquet_rates",
                table: "quotations",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Vendor_Rates",
                table: "quotations",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Banquet_rates",
                table: "quotations");

            migrationBuilder.DropColumn(
                name: "Vendor_Rates",
                table: "quotations");
        }
    }
}
