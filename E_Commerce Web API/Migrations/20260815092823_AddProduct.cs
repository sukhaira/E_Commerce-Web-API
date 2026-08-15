using E_Commerce_Web_API.Models;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

#nullable disable

namespace E_Commerce_Web_API.Migrations
{
    /// <inheritdoc />
    public partial class AddProduct : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
               name: "Products",
               columns: table => new
               {
                   Id = table.Column<int>(type: "int", nullable: false)
                       .Annotation("SqlServer:Identity", "1, 1"),
                   Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                   Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                   Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                   StockQuantity = table.Column<decimal>(type: "decimal(18,2)", nullable: true),  
                   CategoryId = table.Column<int>(type: "int", nullable: false),
                   Category = table.Column<Category>(type: "Category", nullable: true)
               },
               constraints: table =>
               {
                   table.PrimaryKey("PK_Products", x => x.Id);
               });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");
        }
    }
}
