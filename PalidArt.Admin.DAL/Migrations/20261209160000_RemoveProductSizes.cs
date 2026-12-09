using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using PalidArt.Admin.DAL.Context;

#nullable disable

namespace PalidArt.Admin.DAL.Migrations;

[DbContext(typeof(PalidArtDbContext))]
[Migration("20261209160000_RemoveProductSizes")]
public partial class RemoveProductSizes : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "ProductSizes");
        migrationBuilder.DropColumn(name: "SelectedSize", table: "OrderItems");
        migrationBuilder.DropColumn(name: "Size", table: "Products");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "Size",
            table: "Products",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "SelectedSize",
            table: "OrderItems",
            type: "int",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "ProductSizes",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Size = table.Column<int>(type: "int", nullable: false),
                Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                LastModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProductSizes", x => x.Id);
                table.ForeignKey(
                    name: "FK_ProductSizes_Products_ProductId",
                    column: x => x.ProductId,
                    principalTable: "Products",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_ProductSizes_ProductId_Size",
            table: "ProductSizes",
            columns: new[] { "ProductId", "Size" },
            unique: true);
    }
}
