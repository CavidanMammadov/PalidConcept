using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using PalidArt.Admin.DAL.Context;

#nullable disable

namespace PalidArt.Admin.DAL.Migrations;

[DbContext(typeof(PalidArtDbContext))]
[Migration("20261209170000_AddProductDiscountedPrice")]
public partial class AddProductDiscountedPrice : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<decimal>(
            name: "DiscountedPrice",
            table: "Products",
            type: "decimal(18,2)",
            precision: 18,
            scale: 2,
            nullable: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "DiscountedPrice",
            table: "Products");
    }
}
