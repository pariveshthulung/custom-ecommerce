using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ecommerce.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CategoryAttributes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Invarients_CategoryId",
                schema: "ecom",
                table: "Invarients");

            migrationBuilder.DropIndex(
                name: "IX_InvarientOptions_InvarientId",
                schema: "ecom",
                table: "InvarientOptions");

            migrationBuilder.CreateIndex(
                name: "IX_Invarients_CategoryId_Name",
                schema: "ecom",
                table: "Invarients",
                columns: new[] { "CategoryId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InvarientOptions_InvarientId_Value",
                schema: "ecom",
                table: "InvarientOptions",
                columns: new[] { "InvarientId", "Value" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Invarients_CategoryId_Name",
                schema: "ecom",
                table: "Invarients");

            migrationBuilder.DropIndex(
                name: "IX_InvarientOptions_InvarientId_Value",
                schema: "ecom",
                table: "InvarientOptions");

            migrationBuilder.CreateIndex(
                name: "IX_Invarients_CategoryId",
                schema: "ecom",
                table: "Invarients",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_InvarientOptions_InvarientId",
                schema: "ecom",
                table: "InvarientOptions",
                column: "InvarientId");
        }
    }
}
